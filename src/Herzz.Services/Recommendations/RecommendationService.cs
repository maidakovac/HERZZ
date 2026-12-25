using System.Globalization;
using Herzz.Model.Enums;
using Herzz.Model.Exceptions;
using Herzz.Model.Recommendations;
using Herzz.Services.Appointments;
using Herzz.Services.Auth;
using Herzz.Services.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace Herzz.Services.Recommendations;

/// <summary>Rule-based preporuke. Pravila i težine su opisani u fajlu recommender-dokumentacija.md.</summary>
public sealed class RecommendationService(HerzzDbContext db, CurrentUser currentUser, IMemoryCache cache)
{
    private const int RecommendationCount = 5;
    private const int ViewHistoryDays = 30;
    private const double MaxRating = 5;

    private const double CategoryWeight = 0.4;
    private const double ViewWeight = 0.2;
    private const double PopularityWeight = 0.2;
    private const double RevenueWeight = 0.1;
    private const double RatingWeight = 0.1;

    private const string StatisticsCacheKey = "service-statistics";
    private static readonly TimeSpan StatisticsCacheDuration = TimeSpan.FromMinutes(10);

    public async Task RecordViewAsync(int serviceId, CancellationToken cancellationToken)
    {
        if (!await db.Services.AnyAsync(x => x.Id == serviceId && x.IsActive, cancellationToken))
        {
            throw new NotFoundException("Usluga nije pronađena.");
        }

        db.ServiceViews.Add(new ServiceView
        {
            UserId = currentUser.Id,
            ServiceId = serviceId,
            ViewedAtUtc = DateTime.UtcNow
        });
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<RecommendationResponse>> GetAsync(CancellationToken cancellationToken)
    {
        var userId = currentUser.Id;
        var now = DateTime.UtcNow;

        var bookedServiceIds = await db.Appointments
            .Where(AppointmentFilters.IsActive)
            .Where(x => x.ClientId == userId && x.StartsAtUtc > now)
            .Select(x => x.ServiceId)
            .Distinct()
            .ToListAsync(cancellationToken);
        var services = await db.Services
            .Include(x => x.Category)
            .AsNoTracking()
            .Where(x => x.IsActive && x.EmployeeServices.Any(link => link.Employee.IsActive))
            .Where(x => !bookedServiceIds.Contains(x.Id))
            .ToListAsync(cancellationToken);

        var categoryCounts = await db.Appointments
            .Where(x => x.ClientId == userId && x.StatusId == AppointmentStatusCode.Completed)
            .GroupBy(x => x.Service.CategoryId)
            .Select(x => new { CategoryId = x.Key, Count = x.Count() })
            .ToDictionaryAsync(x => x.CategoryId, x => x.Count, cancellationToken);
        var viewsFrom = now.AddDays(-ViewHistoryDays);
        var viewCounts = await db.ServiceViews
            .Where(x => x.UserId == userId && x.ViewedAtUtc >= viewsFrom)
            .GroupBy(x => x.ServiceId)
            .Select(x => new { ServiceId = x.Key, Count = x.Count() })
            .ToDictionaryAsync(x => x.ServiceId, x => x.Count, cancellationToken);
        var statistics = await GetStatisticsAsync(cancellationToken);

        var recommendations = services
            .Select(service => Score(service, categoryCounts, viewCounts, statistics))
            .OrderByDescending(x => x.Score)
            .ThenBy(x => x.ServiceName)
            .Take(RecommendationCount)
            .ToList();

        await SaveAsync(userId, recommendations, now, cancellationToken);
        return recommendations;
    }

    private static RecommendationResponse Score(
        Service service,
        Dictionary<int, int> categoryCounts,
        Dictionary<int, int> viewCounts,
        Dictionary<int, ServiceStatistics> statistics)
    {
        var salon = statistics.GetValueOrDefault(service.Id) ?? new ServiceStatistics(0, 0, null);
        var rating = salon.AverageRating ?? 0;

        RecommendationSignal[] signals =
        [
            new(Ratio(categoryCounts.GetValueOrDefault(service.CategoryId), categoryCounts.Values.Sum()),
                CategoryWeight,
                $"Preporučeno jer često birate usluge iz grupe {service.Category.Name}."),
            new(Ratio(viewCounts.GetValueOrDefault(service.Id), viewCounts.Values.DefaultIfEmpty().Max()),
                ViewWeight,
                "Preporučeno jer ste nedavno gledali ovu uslugu."),
            new(Ratio(salon.CompletedCount, statistics.Values.Select(x => x.CompletedCount).DefaultIfEmpty().Max()),
                PopularityWeight,
                "Preporučeno jer je među najtraženijim uslugama salona."),
            new(Ratio((double)salon.Revenue, (double)statistics.Values.Select(x => x.Revenue).DefaultIfEmpty().Max()),
                RevenueWeight,
                "Preporučeno jer je među uslugama u koje klijenti salona najviše ulažu."),
            new(rating / MaxRating,
                RatingWeight,
                $"Preporučeno jer je klijenti ocjenjuju prosjekom {rating.ToString("0.0", CultureInfo.InvariantCulture)}.")
        ];

        return new RecommendationResponse
        {
            ServiceId = service.Id,
            ServiceName = service.Name,
            CategoryName = service.Category.Name,
            DurationMinutes = service.DurationMinutes,
            Price = service.Price,
            ImageId = service.ImageId,
            Score = Math.Round(signals.Sum(x => x.Contribution), 4),
            Explanation = signals.MaxBy(x => x.Contribution)!.Explanation
        };
    }

    private static double Ratio(double value, double total) => total > 0 ? value / total : 0;

    private async Task<Dictionary<int, ServiceStatistics>> GetStatisticsAsync(CancellationToken cancellationToken) =>
        (await cache.GetOrCreateAsync(StatisticsCacheKey, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = StatisticsCacheDuration;
            var usage = await db.Appointments
                .Where(x => x.StatusId == AppointmentStatusCode.Completed)
                .GroupBy(x => x.ServiceId)
                .Select(x => new
                {
                    ServiceId = x.Key,
                    Count = x.Count(),
                    Revenue = x.Sum(appointment => appointment.Price - appointment.DiscountAmount)
                })
                .ToListAsync(cancellationToken);
            var ratings = await db.Reviews
                .GroupBy(x => x.Appointment.ServiceId)
                .Select(x => new { ServiceId = x.Key, Average = x.Average(review => (double)review.Rating) })
                .ToDictionaryAsync(x => x.ServiceId, x => x.Average, cancellationToken);

            return usage.ToDictionary(
                x => x.ServiceId,
                x => new ServiceStatistics(
                    x.Count, x.Revenue, ratings.TryGetValue(x.ServiceId, out var average) ? average : null));
        }))!;

    /// <summary>Čuva se jedan skup preporuka po klijentu dnevno, za kasniju analizu.</summary>
    private async Task SaveAsync(
        int userId, List<RecommendationResponse> recommendations, DateTime now, CancellationToken cancellationToken)
    {
        var todays = await db.Recommendations
            .Where(x => x.UserId == userId && x.CreatedAtUtc >= now.Date)
            .ToListAsync(cancellationToken);
        db.Recommendations.RemoveRange(todays);
        db.Recommendations.AddRange(recommendations.Select(x => new Recommendation
        {
            UserId = userId,
            ServiceId = x.ServiceId,
            Score = x.Score,
            Explanation = x.Explanation,
            CreatedAtUtc = now
        }));
        await db.SaveChangesAsync(cancellationToken);
    }
}
