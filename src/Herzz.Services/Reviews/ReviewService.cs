using System.Linq.Expressions;
using Herzz.Model.Enums;
using Herzz.Model.Exceptions;
using Herzz.Model.Paging;
using Herzz.Model.Reviews;
using Herzz.Services.Appointments;
using Herzz.Services.Auth;
using Herzz.Services.Database;
using Herzz.Services.Paging;
using Microsoft.EntityFrameworkCore;

namespace Herzz.Services.Reviews;

public sealed class ReviewService(HerzzDbContext db, CurrentUser currentUser, AppointmentNotifier notifier)
{
    public Task<PagedResult<ReviewResponse>> SearchAsync(ReviewSearch search, CancellationToken cancellationToken)
    {
        var query = db.Reviews.AsQueryable();
        if (search.ServiceId is not null)
        {
            query = query.Where(x => x.Appointment.ServiceId == search.ServiceId);
        }

        if (search.EmployeeId is not null)
        {
            query = query.Where(x => x.Appointment.EmployeeId == search.EmployeeId);
        }

        if (search.Rating is not null)
        {
            query = query.Where(x => x.Rating == search.Rating);
        }

        return query
            .OrderByDescending(x => x.Id)
            .Select(CreateMapping())
            .ToPagedResultAsync(search, cancellationToken);
    }

    public async Task<ReviewResponse> CreateAsync(CreateReviewRequest request, CancellationToken cancellationToken)
    {
        var userId = currentUser.Id;
        var appointment = await db.Appointments
            .Include(x => x.Client)
            .Include(x => x.Service)
            .Include(x => x.Review)
            .FirstOrDefaultAsync(x => x.Id == request.AppointmentId && x.ClientId == userId, cancellationToken)
            ?? throw new NotFoundException("Termin nije pronađen.");
        if (appointment.StatusId != AppointmentStatusCode.Completed)
        {
            throw new BusinessException("Ocijeniti se može samo završen termin.");
        }

        if (appointment.Review is not null)
        {
            throw new BusinessException("Ovaj termin je već ocijenjen.");
        }

        var review = new Review { Appointment = appointment, CreatedAtUtc = DateTime.UtcNow };
        Apply(review, request);
        db.Reviews.Add(review);
        await notifier.NotifyAdminsAsync(appointment, "Nova recenzija",
            $"{appointment.Client.FirstName} {appointment.Client.LastName}: ocjena {review.Rating}/5 za uslugu {appointment.Service.Name}.",
            cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        return await GetAsync(review.Id, cancellationToken);
    }

    public async Task<ReviewResponse> UpdateAsync(
        int id, UpdateReviewRequest request, CancellationToken cancellationToken)
    {
        var userId = currentUser.Id;
        var review = await db.Reviews.FirstOrDefaultAsync(
            x => x.Id == id && x.Appointment.ClientId == userId, cancellationToken)
            ?? throw ReviewNotFound();
        Apply(review, request);
        await db.SaveChangesAsync(cancellationToken);
        return await GetAsync(id, cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var review = await db.Reviews.FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw ReviewNotFound();
        db.Reviews.Remove(review);
        await db.SaveChangesAsync(cancellationToken);
    }

    private Task<ReviewResponse> GetAsync(int id, CancellationToken cancellationToken) =>
        db.Reviews.Where(x => x.Id == id).Select(CreateMapping()).FirstAsync(cancellationToken);

    private Expression<Func<Review, ReviewResponse>> CreateMapping()
    {
        var userId = currentUser.Id;
        var isAdmin = currentUser.IsAdmin;
        return review => new ReviewResponse
        {
            Id = review.Id,
            AppointmentId = review.AppointmentId,
            ClientName = isAdmin || review.Appointment.ClientId == userId
                ? review.Appointment.Client.FirstName + " " + review.Appointment.Client.LastName
                : review.Appointment.Client.FirstName + " " + review.Appointment.Client.LastName.Substring(0, 1) + ".",
            ServiceName = review.Appointment.Service.Name,
            EmployeeName = review.Appointment.Employee.FirstName + " " + review.Appointment.Employee.LastName,
            Rating = review.Rating,
            Comment = review.Comment,
            CreatedAtUtc = review.CreatedAtUtc,
            IsMine = review.Appointment.ClientId == userId
        };
    }

    private static void Apply(Review review, UpdateReviewRequest request)
    {
        review.Rating = request.Rating;
        review.Comment = string.IsNullOrWhiteSpace(request.Comment) ? null : request.Comment.Trim();
    }

    private static NotFoundException ReviewNotFound() => new("Recenzija nije pronađena.");
}
