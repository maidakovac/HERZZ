using Herzz.Services.Auth;
using Microsoft.AspNetCore.SignalR;

namespace Herzz.Services.Notifications;

public sealed class TokenUserIdProvider : IUserIdProvider
{
    public string? GetUserId(HubConnectionContext connection) =>
        connection.User.FindFirst(TokenClaims.UserId)?.Value;
}
