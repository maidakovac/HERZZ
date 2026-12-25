using System.Linq.Expressions;
using Herzz.Model.Exceptions;
using Herzz.Model.SalonServices;
using Herzz.Services.Auth;
using Herzz.Services.Crud;
using Herzz.Services.Database;
using Herzz.Services.Images;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Herzz.Services.SalonServices;

/// <summary>Katalog usluga salona. Klijenti vide samo aktivne usluge.</summary>
public sealed class SalonServiceService(HerzzDbContext db, CurrentUser currentUser, ImageService imageService)
    : NamedCrudService<Service, ServiceResponse, ServiceSearch, ServiceRequest>(db)
{
    protected override string NotFoundMessage => "Usluga nije pronađena.";
    protected override string InUseMessage =>
        "Usluga se ne može obrisati jer postoje termini za nju. Možete je deaktivirati.";

    protected override Expression<Func<Service, ServiceResponse>> ToResponse => service => new ServiceResponse
    {
        Id = service.Id,
        Name = service.Name,
        Description = service.Description,
        DurationMinutes = service.DurationMinutes,
        Price = service.Price,
        IsActive = service.IsActive,
        CategoryId = service.CategoryId,
        CategoryName = service.Category.Name,
        ImageId = service.ImageId,
        AverageRating = Db.Reviews
            .Where(x => x.Appointment.ServiceId == service.Id)
            .Average(x => (double?)x.Rating),
        ReviewCount = Db.Reviews.Count(x => x.Appointment.ServiceId == service.Id),
        IsInUse = Db.Appointments.Any(x => x.ServiceId == service.Id)
    };

    public async Task<ServiceResponse> UpdateImageAsync(int id, IFormFile file, CancellationToken cancellationToken)
    {
        var service = await FindAsync(id, cancellationToken);
        await imageService.ReplaceAsync(service, file, cancellationToken);
        await Db.SaveChangesAsync(cancellationToken);
        return await GetAsync(id, cancellationToken);
    }

    protected override IQueryable<Service> OnlyVisible(IQueryable<Service> query) =>
        currentUser.IsAdmin ? query : query.Where(x => x.IsActive);

    protected override IQueryable<Service> Filter(IQueryable<Service> query, ServiceSearch search)
    {
        query = base.Filter(query, search);

        if (search.CategoryId is not null)
        {
            query = query.Where(x => x.CategoryId == search.CategoryId);
        }

        if (search.EmployeeId is not null)
        {
            query = query.Where(x => x.EmployeeServices.Any(link => link.EmployeeId == search.EmployeeId));
        }

        if (search.MinPrice is not null)
        {
            query = query.Where(x => x.Price >= search.MinPrice);
        }

        if (search.MaxPrice is not null)
        {
            query = query.Where(x => x.Price <= search.MaxPrice);
        }

        if (search.IsActive is not null)
        {
            query = query.Where(x => x.IsActive == search.IsActive);
        }

        return query;
    }

    protected override async Task ApplyAsync(
        Service entity, ServiceRequest request, CancellationToken cancellationToken)
    {
        if (!await Db.ServiceCategories.AnyAsync(x => x.Id == request.CategoryId, cancellationToken))
        {
            throw new FieldValidationException(nameof(request.CategoryId), "Odabrana vrsta usluge ne postoji.");
        }

        entity.Name = await GetUniqueNameAsync(entity.Id, request.Name, cancellationToken);
        entity.Description = request.Description.Trim();
        entity.DurationMinutes = request.DurationMinutes;
        entity.Price = request.Price;
        entity.CategoryId = request.CategoryId;
        entity.IsActive = request.IsActive;
    }

    protected override void OnDeleting(Service entity) => imageService.Remove(entity);
}
