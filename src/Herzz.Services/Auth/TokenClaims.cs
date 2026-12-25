namespace Herzz.Services.Auth;

public static class TokenClaims
{
    public const string UserId = "sub";
    public const string TokenId = "jti";
    public const string ExpiresAt = "exp";
    public const string Role = "role";
}
