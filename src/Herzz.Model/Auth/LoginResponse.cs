using Herzz.Model.Users;

namespace Herzz.Model.Auth;

public sealed record LoginResponse(string Token, DateTime ExpiresAtUtc, UserResponse User);
