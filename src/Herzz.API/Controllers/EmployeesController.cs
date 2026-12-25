using Herzz.Model.Constants;
using Herzz.Model.Employees;
using Herzz.Services.Employees;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Herzz.API.Controllers;

[Route("employees")]
public class EmployeesController(EmployeeManagementService employeeService)
    : CrudController<EmployeeResponse, EmployeeSearch, EmployeeRequest>(employeeService)
{
    [Authorize(Roles = RoleNames.Admin)]
    [HttpPut("{id:int}/image")]
    public Task<EmployeeResponse> UpdateImage(int id, IFormFile file, CancellationToken cancellationToken) =>
        employeeService.UpdateImageAsync(id, file, cancellationToken);
}
