using Herzz.Model.Exceptions;
using Herzz.Model.Users;
using Herzz.Services.Auth;
using Herzz.Services.Database;
using Herzz.Services.Images;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Herzz.Services.Users;

public sealed class ProfileService(
    HerzzDbContext db, CurrentUser currentUser, UserValidator userValidator, ImageService imageService)
{
    public async Task<UserResponse> GetAsync(CancellationToken cancellationToken) =>
        await db.Users
            .Where(x => x.Id == currentUser.Id)
            .Select(UserMapping.ToResponse)
            .FirstOrDefaultAsync(cancellationToken)
        ?? throw UserNotFound();

    public async Task<UserResponse> UpdateAsync(ProfileRequest request, CancellationToken cancellationToken)
    {
        var user = await FindUserAsync(cancellationToken);
        await userValidator.ValidateAsync(request, user.Id, cancellationToken);

        user.FirstName = request.FirstName.Trim();
        user.LastName = request.LastName.Trim();
        user.Email = request.Email;
        user.PhoneNumber = request.PhoneNumber;
        user.CityId = request.CityId;
        await db.SaveChangesAsync(cancellationToken);

        return await GetAsync(cancellationToken);
    }

    public async Task ChangePasswordAsync(ChangePasswordRequest request, CancellationToken cancellationToken)
    {
        var user = await FindUserAsync(cancellationToken);
        if (!BCrypt.Net.BCrypt.Verify(request.CurrentPassword, user.PasswordHash))
        {
            throw new FieldValidationException(nameof(request.CurrentPassword), "Trenutna lozinka nije ispravna.");
        }

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<UserResponse> UpdateImageAsync(IFormFile file, CancellationToken cancellationToken)
    {
        var user = await FindUserAsync(cancellationToken);
        await imageService.ReplaceAsync(user, file, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        return await GetAsync(cancellationToken);
    }

    private async Task<User> FindUserAsync(CancellationToken cancellationToken) =>
        await db.Users.FirstOrDefaultAsync(x => x.Id == currentUser.Id, cancellationToken) ?? throw UserNotFound();

    private static NotFoundException UserNotFound() => new("Korisnik nije pronađen.");
}
