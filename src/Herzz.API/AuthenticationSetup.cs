using System.Text;
using Herzz.Services.Auth;
using Herzz.Services.Notifications;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Herzz.API;

public static class AuthenticationSetup
{
    public static void AddJwtAuthentication(this IServiceCollection services)
    {
        services.AddOptions<JwtOptions>()
            .BindConfiguration(JwtOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>(Configure);

        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());
    }

    private static void Configure(JwtBearerOptions bearer, IOptions<JwtOptions> jwt)
    {
        bearer.MapInboundClaims = false;
        bearer.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = jwt.Value.Issuer,
            ValidAudience = jwt.Value.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Value.Key)),
            NameClaimType = TokenClaims.UserId,
            RoleClaimType = TokenClaims.Role,
            ClockSkew = TimeSpan.FromSeconds(30)
        };
        bearer.Events = new JwtBearerEvents
        {
            OnMessageReceived = ReadHubTokenAsync,
            OnTokenValidated = RejectRevokedTokenAsync
        };
    }

    /// <summary>WebSocket veza ne može slati Authorization zaglavlje, pa SignalR token šalje kroz adresu.</summary>
    private static Task ReadHubTokenAsync(MessageReceivedContext context)
    {
        if (context.HttpContext.Request.Path.StartsWithSegments(NotificationHub.Path))
        {
            context.Token = context.Request.Query["access_token"];
        }

        return Task.CompletedTask;
    }

    private static async Task RejectRevokedTokenAsync(TokenValidatedContext context)
    {
        var tokenId = context.Principal?.FindFirst(TokenClaims.TokenId)?.Value;
        var revocationService = context.HttpContext.RequestServices.GetRequiredService<TokenRevocationService>();

        if (tokenId is null || await revocationService.IsRevokedAsync(tokenId, context.HttpContext.RequestAborted))
        {
            context.Fail("Token je odjavljen.");
        }
    }
}
