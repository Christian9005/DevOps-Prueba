using Microsoft.Extensions.Caching.Distributed;

namespace DevOps.Microservice.Api.Security;

public sealed class ReplayProtectionStore(IDistributedCache cache)
{
    public async Task<bool> TryAcceptAsync(
        string jwtId,
        DateTimeOffset expiresAt,
        CancellationToken cancellationToken)
    {
        var cacheKey = $"jwt:jti:{jwtId}";
        var existing = await cache.GetStringAsync(cacheKey, cancellationToken);
        if (existing is not null)
        {
            return false;
        }

        var ttl = expiresAt - DateTimeOffset.UtcNow;
        if (ttl <= TimeSpan.Zero)
        {
            return false;
        }

        await cache.SetStringAsync(
            cacheKey,
            "used",
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = ttl
            },
            cancellationToken);

        return true;
    }
}
