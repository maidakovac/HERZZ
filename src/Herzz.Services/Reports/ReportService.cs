using Herzz.Model.Enums;
using Herzz.Model.Reports;
using Herzz.Services.Database;
using Microsoft.EntityFrameworkCore;

namespace Herzz.Services.Reports;

public sealed class ReportService(HerzzDbContext db)
{
    /// <summary>
    /// Prihod se računa po datumu uplate i umanjuje za refunde, a broj termina po datumu termina.
    /// </summary>
    public async Task<BusinessReportResponse> GetAsync(ReportQuery query, CancellationToken cancellationToken)
    {
        var from = SalonClock.ToUtc(query.DateFrom!.Value, TimeOnly.MinValue);
        var to = SalonClock.ToUtc(query.DateTo!.Value.AddDays(1), TimeOnly.MinValue);

        var revenue = await db.Payments
            .Where(x => x.Status == PaymentStatus.Succeeded && x.PaidAtUtc >= from && x.PaidAtUtc < to)
            .Select(x => new
            {
                Category = x.Appointment.Service.Category.Name,
                Service = x.Appointment.Service.Name,
                Employee = x.Appointment.Employee.FirstName + " " + x.Appointment.Employee.LastName,
                Amount = x.Refund == null || x.Refund.Status == RefundStatus.Failed ? x.Amount : x.Amount - x.Refund.Amount
            })
            .GroupBy(x => new { x.Category, x.Service, x.Employee })
            .Select(x => new { x.Key.Category, x.Key.Service, x.Key.Employee, Revenue = x.Sum(row => row.Amount) })
            .ToListAsync(cancellationToken);
        var appointments = await db.Appointments
            .Where(x => x.StartsAtUtc >= from && x.StartsAtUtc < to)
            .GroupBy(x => new { x.StatusId, Service = x.Service.Name })
            .Select(x => new { x.Key.StatusId, x.Key.Service, Count = x.Count() })
            .ToListAsync(cancellationToken);
        var completed = appointments.Where(x => x.StatusId == AppointmentStatusCode.Completed).ToList();

        return new BusinessReportResponse
        {
            TotalRevenue = revenue.Sum(x => x.Revenue),
            AppointmentCount = appointments.Sum(x => x.Count),
            CompletedCount = completed.Sum(x => x.Count),
            CancelledCount = appointments.Where(x => x.StatusId == AppointmentStatusCode.Cancelled).Sum(x => x.Count),
            RevenueByCategory = SumBy(revenue, x => x.Category, x => x.Revenue),
            RevenueByService = SumBy(revenue, x => x.Service, x => x.Revenue),
            RevenueByEmployee = SumBy(revenue, x => x.Employee, x => x.Revenue),
            TopServices = [.. completed.OrderByDescending(x => x.Count).Select(x => new ServiceUsageItem(x.Service, x.Count))]
        };
    }

    private static IReadOnlyList<RevenueItem> SumBy<T>(
        IEnumerable<T> rows, Func<T, string> name, Func<T, decimal> amount) =>
        [.. rows
            .GroupBy(name)
            .Select(x => new RevenueItem(x.Key, x.Sum(amount)))
            .OrderByDescending(x => x.Revenue)];
}
