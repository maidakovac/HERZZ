using System.Linq.Expressions;
using Herzz.Model.Employees;
using Herzz.Model.Exceptions;
using Herzz.Services.Auth;
using Herzz.Services.Crud;
using Herzz.Services.Database;
using Herzz.Services.Images;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Herzz.Services.Employees;

/// <summary>Radnice salona. Klijenti vide samo aktivne radnice, bez broja telefona.</summary>
public sealed class EmployeeManagementService(HerzzDbContext db, CurrentUser currentUser, ImageService imageService)
    : CrudService<Employee, EmployeeResponse, EmployeeSearch, EmployeeRequest>(db)
{
    protected override string NotFoundMessage => "Radnica nije pronađena.";
    protected override string InUseMessage =>
        "Radnica se ne može obrisati jer ima termine. Možete je deaktivirati.";

    protected override Expression<Func<Employee, EmployeeResponse>> ToResponse
    {
        get
        {
            var isAdmin = currentUser.IsAdmin;
            return employee => new EmployeeResponse
            {
                Id = employee.Id,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                PhoneNumber = isAdmin ? employee.PhoneNumber : null,
                Biography = employee.Biography,
                IsActive = employee.IsActive,
                ImageId = employee.ImageId,
                Services = employee.EmployeeServices
                    .OrderBy(x => x.Service.Name)
                    .Select(x => new EmployeeServiceItem(x.ServiceId, x.Service.Name))
                    .ToList(),
                IsInUse = Db.Appointments.Any(x => x.EmployeeId == employee.Id)
            };
        }
    }

    public async Task<EmployeeResponse> UpdateImageAsync(int id, IFormFile file, CancellationToken cancellationToken)
    {
        var employee = await FindAsync(id, cancellationToken);
        await imageService.ReplaceAsync(employee, file, cancellationToken);
        await Db.SaveChangesAsync(cancellationToken);
        return await GetAsync(id, cancellationToken);
    }

    protected override IQueryable<Employee> OnlyVisible(IQueryable<Employee> query) =>
        currentUser.IsAdmin ? query : query.Where(x => x.IsActive);

    protected override IQueryable<Employee> IncludeForEdit(IQueryable<Employee> query) =>
        query.Include(x => x.EmployeeServices);

    protected override IQueryable<Employee> Filter(IQueryable<Employee> query, EmployeeSearch search)
    {
        if (!string.IsNullOrWhiteSpace(search.Name))
        {
            query = query.Where(x => (x.FirstName + " " + x.LastName).Contains(search.Name));
        }

        if (search.ServiceId is not null)
        {
            query = query.Where(x => x.EmployeeServices.Any(link => link.ServiceId == search.ServiceId));
        }

        if (search.IsActive is not null)
        {
            query = query.Where(x => x.IsActive == search.IsActive);
        }

        return query;
    }

    protected override async Task ApplyAsync(
        Employee entity, EmployeeRequest request, CancellationToken cancellationToken)
    {
        var serviceIds = request.ServiceIds.Distinct().ToList();
        var existingCount = await Db.Services.CountAsync(x => serviceIds.Contains(x.Id), cancellationToken);
        if (existingCount != serviceIds.Count)
        {
            throw new FieldValidationException(nameof(request.ServiceIds), "Odabrana usluga ne postoji.");
        }

        entity.FirstName = request.FirstName.Trim();
        entity.LastName = request.LastName.Trim();
        entity.PhoneNumber = request.PhoneNumber;
        entity.Biography = request.Biography.Trim();
        entity.IsActive = request.IsActive;
        UpdateServices(entity, serviceIds);
    }

    protected override void OnDeleting(Employee entity) => imageService.Remove(entity);

    private static void UpdateServices(Employee employee, List<int> serviceIds)
    {
        foreach (var removed in employee.EmployeeServices.Where(x => !serviceIds.Contains(x.ServiceId)).ToList())
        {
            employee.EmployeeServices.Remove(removed);
        }

        var currentIds = employee.EmployeeServices.Select(x => x.ServiceId).ToHashSet();
        foreach (var addedId in serviceIds.Where(x => !currentIds.Contains(x)))
        {
            employee.EmployeeServices.Add(new EmployeeService { ServiceId = addedId });
        }
    }
}
