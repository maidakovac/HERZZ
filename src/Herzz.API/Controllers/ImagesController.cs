using Herzz.Services.Images;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Herzz.API.Controllers;

[ApiController]
[Authorize]
[Route("images")]
public class ImagesController(ImageService imageService) : ControllerBase
{
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id, CancellationToken cancellationToken)
    {
        var image = await imageService.GetAsync(id, cancellationToken);
        return File(image.Content, image.ContentType);
    }
}
