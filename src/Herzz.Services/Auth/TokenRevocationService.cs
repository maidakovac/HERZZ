using Herzz.Services.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace Herzz.Services.Auth;

/// <summary>Odjavljeni tokeni. Provjera se radi pri svakom zahtjevu, pa se rezultat kešira.</summary>
public sealed class TokenRevocationService(HerzzDbContext db, IMemoryCache cache)
{
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5);

    public Task<bool> IsRevokedAsync(string tokenId, CancellationToken cancellationToken) =>
        cache.GetOrCreateAsync(CacheKey(tokenId), entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = CacheDuration;
            return db.RevokedTokens.AnyAsync(x => x.TokenId == tokenId, cancellationToken);
        });

    public async Task RevokeAsync(CurrentUser user, CancellationToken cancellationToken)
    {
        db.RevokedTokens.Add(new RevokedToken
        {
            TokenId = user.TokenId,
            UserId = user.Id,
            ExpiresAtUtc = user.TokenExpiresAtUtc
        });
        await db.SaveChangesAsync(cancellationToken);
        cache.Set(CacheKey(user.TokenId), true, CacheDuration);
    }

    private static string CacheKey(string tokenId) => $"revoked-token:{tokenId}";
}
