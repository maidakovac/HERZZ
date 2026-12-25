using System.Security.Cryptography;
using Herzz.Model.Auth;
using Herzz.Model.Constants;
using Herzz.Model.Exceptions;
using Herzz.Services.Database;
using Herzz.Services.Messaging;
using Herzz.Services.Users;
using Microsoft.EntityFrameworkCore;

namespace Herzz.Services.Auth;

public sealed class AuthService(
    HerzzDbContext db,
    TokenService tokenService,
    TokenRevocationService tokenRevocationService,
    UserValidator userValidator,
    CurrentUser currentUser,
    IEmailPublisher emailPublisher)
{
    private const int ResetCodeLength = 8;
    private const int ResetCodeValidMinutes = 15;

    // Bez znakova koji se lako zamijene (0/O, 1/I/L).
    private const string ResetCodeCharacters = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";

    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var account = await db.Users
            .Where(x => x.Username == request.Username)
            .Select(x => new { x.Id, x.PasswordHash })
            .FirstOrDefaultAsync(cancellationToken);

        if (account is null || !BCrypt.Net.BCrypt.Verify(request.Password, account.PasswordHash))
        {
            throw new InvalidCredentialsException();
        }

        var user = await db.Users
            .Where(x => x.Id == account.Id)
            .Select(UserMapping.ToResponse)
            .FirstAsync(cancellationToken);
        var (token, expiresAt) = tokenService.Create(user.Id, user.Roles);

        return new LoginResponse(token, expiresAt, user);
    }

    public async Task RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        if (await db.Users.AnyAsync(x => x.Username == request.Username, cancellationToken))
        {
            throw new FieldValidationException(nameof(request.Username), "Korisničko ime je zauzeto.");
        }

        await userValidator.ValidateAsync(request, userId: null, cancellationToken);
        var clientRole = await db.Roles.FirstAsync(x => x.Name == RoleNames.Client, cancellationToken);

        db.Users.Add(new User
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Username = request.Username,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,
            CityId = request.CityId,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            CreatedAtUtc = DateTime.UtcNow,
            UserRoles = [new UserRole { Role = clientRole }]
        });
        await db.SaveChangesAsync(cancellationToken);
    }

    public Task LogoutAsync(CancellationToken cancellationToken) =>
        tokenRevocationService.RevokeAsync(currentUser, cancellationToken);

    /// <summary>Za nepostojeći email ne javlja grešku, da se ne otkriva ko ima nalog.</summary>
    public async Task ForgotPasswordAsync(ForgotPasswordRequest request, CancellationToken cancellationToken)
    {
        var user = await db.Users.FirstOrDefaultAsync(x => x.Email == request.Email, cancellationToken);
        if (user is null)
        {
            return;
        }

        var code = RandomNumberGenerator.GetString(ResetCodeCharacters, ResetCodeLength);
        db.PasswordResetCodes.Add(new PasswordResetCode
        {
            UserId = user.Id,
            CodeHash = BCrypt.Net.BCrypt.HashPassword(code),
            ExpiresAtUtc = DateTime.UtcNow.AddMinutes(ResetCodeValidMinutes)
        });
        await db.SaveChangesAsync(cancellationToken);

        await emailPublisher.PublishAsync(
            EmailTemplates.PasswordReset(user.Email, user.FirstName, code, ResetCodeValidMinutes),
            cancellationToken);
    }

    public async Task ResetPasswordAsync(ResetPasswordRequest request, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var resetCode = await db.PasswordResetCodes
            .Include(x => x.User)
            .Where(x => x.User.Email == request.Email)
            .OrderByDescending(x => x.Id)
            .FirstOrDefaultAsync(cancellationToken);

        var isValid = resetCode is { UsedAtUtc: null }
            && resetCode.ExpiresAtUtc > now
            && BCrypt.Net.BCrypt.Verify(request.Code.Trim().ToUpperInvariant(), resetCode.CodeHash);
        if (!isValid)
        {
            throw new FieldValidationException(nameof(request.Code), "Kod nije ispravan ili je istekao.");
        }

        resetCode!.UsedAtUtc = now;
        resetCode.User.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
        await db.SaveChangesAsync(cancellationToken);
    }
}
