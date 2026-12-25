using Herzz.Model.Users;
using Herzz.Services.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Herzz.API.Controllers;

[ApiController]
[Authorize]
[Route("profile")]
public class ProfileController(ProfileService profileService) : ControllerBase
{
    [HttpGet]
    public Task<UserResponse> Get(CancellationToken cancellationToken) =>
        profileService.GetAsync(cancellationToken);

    [HttpPut]
    public Task<UserResponse> Update(ProfileRequest request, CancellationToken cancellationToken) =>
        profileService.UpdateAsync(request, cancellationToken);

    [HttpPut("password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest request, CancellationToken cancellationToken)
    {
        await profileService.ChangePasswordAsync(request, cancellationToken);
        return NoContent();
    }

    [HttpPut("image")]
    public Task<UserResponse> UpdateImage(IFormFile file, CancellationToken cancellationToken) =>
        profileService.UpdateImageAsync(file, cancellationToken);
}
