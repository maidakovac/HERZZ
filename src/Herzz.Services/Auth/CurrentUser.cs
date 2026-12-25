using System.Security.Claims;
using Herzz.Model.Constants;
using Microsoft.AspNetCore.Http;

namespace Herzz.Services.Auth;

/// <summary>Prijavljeni korisnik, isključivo iz provjerenog JWT tokena.</summary>
public sealed class CurrentUser(IHttpContextAccessor httpContextAccessor)
{
    public int Id => int.Parse(GetClaim(TokenClaims.UserId));

    public bool IsAdmin => Principal.IsInRole(RoleNames.Admin);

    public string TokenId => GetClaim(TokenClaims.TokenId);

    public DateTime TokenExpiresAtUtc =>
        DateTimeOffset.FromUnixTimeSeconds(long.Parse(GetClaim(TokenClaims.ExpiresAt))).UtcDateTime;

    private ClaimsPrincipal Principal => httpContextAccessor.HttpContext?.User
        ?? throw new InvalidOperationException("Korisnik je dostupan samo tokom HTTP zahtjeva.");

    private string GetClaim(string type) => Principal.FindFirst(type)?.Value
        ?? throw new InvalidOperationException($"Token ne sadrži podatak {type}.");
}
