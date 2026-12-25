using Herzz.Model.Enums;
using Herzz.Model.Exceptions;
using Herzz.Model.Loyalty;
using Herzz.Model.Paging;
using Herzz.Services.Auth;
using Herzz.Services.Database;
using Herzz.Services.Paging;
using Microsoft.EntityFrameworkCore;

namespace Herzz.Services.Loyalty;

public sealed class LoyaltyService(HerzzDbContext db, CurrentUser currentUser)
{
    public async Task<LoyaltySummaryResponse> GetSummaryAsync(CancellationToken cancellationToken)
    {
        var settings = await FindSettingsAsync(cancellationToken);
        return new LoyaltySummaryResponse
        {
            Balance = await GetBalanceAsync(currentUser.Id, cancellationToken),
            PointsForDiscount = settings.PointsForDiscount,
            DiscountPercent = settings.DiscountPercent,
            AmountPerPoint = settings.AmountPerPoint
        };
    }

    public Task<PagedResult<LoyaltyTransactionResponse>> SearchTransactionsAsync(
        PagedQuery paging, CancellationToken cancellationToken)
    {
        var userId = currentUser.Id;
        return db.LoyaltyTransactions
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ThenByDescending(x => x.Id)
            .Select(x => new LoyaltyTransactionResponse
            {
                Id = x.Id,
                Points = x.Points,
                Type = x.Type,
                ServiceName = x.Appointment.Service.Name,
                CreatedAtUtc = x.CreatedAtUtc
            })
            .ToPagedResultAsync(paging, cancellationToken);
    }

    public Task<LoyaltySettingsResponse> GetSettingsAsync(CancellationToken cancellationToken) =>
        db.LoyaltySettings
            .Select(x => new LoyaltySettingsResponse
            {
                AmountPerPoint = x.AmountPerPoint,
                PointsForDiscount = x.PointsForDiscount,
                DiscountPercent = x.DiscountPercent,
                UpdatedAtUtc = x.UpdatedAtUtc,
                UpdatedByName = x.UpdatedByUser.FirstName + " " + x.UpdatedByUser.LastName
            })
            .SingleAsync(cancellationToken);

    public async Task<LoyaltySettingsResponse> UpdateSettingsAsync(
        LoyaltySettingsRequest request, CancellationToken cancellationToken)
    {
        var settings = await FindSettingsAsync(cancellationToken);
        settings.AmountPerPoint = request.AmountPerPoint;
        settings.PointsForDiscount = request.PointsForDiscount;
        settings.DiscountPercent = request.DiscountPercent;
        settings.UpdatedAtUtc = DateTime.UtcNow;
        settings.UpdatedByUserId = currentUser.Id;
        await db.SaveChangesAsync(cancellationToken);
        return await GetSettingsAsync(cancellationToken);
    }

    /// <summary>Umanjuje iznos termina i skida bodove. Snima servis koji je pozvao metodu.</summary>
    public async Task RedeemAsync(Appointment appointment, DateTime now, CancellationToken cancellationToken)
    {
        var settings = await FindSettingsAsync(cancellationToken);
        var balance = await GetBalanceAsync(appointment.ClientId, cancellationToken);
        if (balance < settings.PointsForDiscount)
        {
            throw new BusinessException(
                $"Za popust je potrebno {settings.PointsForDiscount} bodova, a trenutno stanje je {balance}.");
        }

        appointment.DiscountAmount = Math.Round(appointment.Price * settings.DiscountPercent / 100, 2);
        AddTransaction(appointment, -settings.PointsForDiscount, LoyaltyTransactionType.Redeemed, now);
    }

    /// <summary>Dodjeljuje bodove za završen i plaćen termin i vraća njihov broj. Snima servis koji je pozvao metodu.</summary>
    public async Task<int> AwardAsync(Appointment appointment, DateTime now, CancellationToken cancellationToken)
    {
        var settings = await FindSettingsAsync(cancellationToken);
        var points = (int)(appointment.AmountDue / settings.AmountPerPoint);
        if (points > 0)
        {
            AddTransaction(appointment, points, LoyaltyTransactionType.Earned, now);
        }

        return points;
    }

    /// <summary>Vraća bodove iskorištene za otkazan termin. Snima servis koji je pozvao metodu.</summary>
    public async Task ReturnAsync(Appointment appointment, DateTime now, CancellationToken cancellationToken)
    {
        var redeemedPoints = await db.LoyaltyTransactions
            .Where(x => x.AppointmentId == appointment.Id && x.Type == LoyaltyTransactionType.Redeemed)
            .Select(x => (int?)x.Points)
            .FirstOrDefaultAsync(cancellationToken);
        if (redeemedPoints is not null)
        {
            AddTransaction(appointment, -redeemedPoints.Value, LoyaltyTransactionType.Returned, now);
        }
    }

    private Task<LoyaltySettings> FindSettingsAsync(CancellationToken cancellationToken) =>
        db.LoyaltySettings.SingleAsync(cancellationToken);

    private Task<int> GetBalanceAsync(int userId, CancellationToken cancellationToken) =>
        db.LoyaltyTransactions.Where(x => x.UserId == userId).SumAsync(x => x.Points, cancellationToken);

    private void AddTransaction(Appointment appointment, int points, LoyaltyTransactionType type, DateTime now) =>
        db.LoyaltyTransactions.Add(new LoyaltyTransaction
        {
            Appointment = appointment,
            UserId = appointment.ClientId,
            Points = points,
            Type = type,
            CreatedAtUtc = now
        });
}
