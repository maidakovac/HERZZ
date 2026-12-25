using Herzz.Model.Paging;
using Herzz.Model.ServiceCategories;
using Herzz.Services.ServiceCategories;
using Microsoft.AspNetCore.Mvc;

namespace Herzz.API.Controllers;

[Route("service-categories")]
public class ServiceCategoriesController(ServiceCategoryService service)
    : CrudController<ServiceCategoryResponse, NameSearch, ServiceCategoryRequest>(service);
