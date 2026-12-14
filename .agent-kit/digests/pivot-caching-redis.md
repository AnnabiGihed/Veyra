# pivot-caching-redis (digest)

Pivot.Framework only after explicit user selection. Pivot.Framework.Infrastructure.Caching — the ICacheService abstraction over Redis IDistributedCache. Use when adding cache-aside reads, caching DTOs in Redis, configuring AddRedisCache (connection string, instance-name key prefix), choosing cache keys/TTLs, or modifying Src/Infrastructure/Pivot.Framework.Infrastructure.Caching (which the Keycloak token cache also builds on).


## API
- Serializes with System.Text.Json: camelCase, `WhenWritingNull` ignored.
- `SetAsync` uses `AbsoluteExpirationRelativeToNow = absoluteExpiry` (no sliding expiration).
- `GetAsync` returns `null` on miss/empty; `ExistsAsync` does a full GET (no `EXISTS` command).
- `T : class` — wrap value types (`record CountDto(int Value)`).

## Registration
- Connection string order: explicit argument → `ConnectionStrings:Redis` → `InvalidOperationException`.
- `instanceName` defaults to **`"TemplatesCore:"`** (legacy name) and is prefixed to every key by StackExchangeRedis.
- Calls `AddStackExchangeRedisCache`, so `IDistributedCache` is also available (the Blazor auth session store uses it directly).
- Calling it twice (e.g. once directly and once via `WithRedisTokenCaching()`) registers `ICacheService` twice; the last registration wins and the Redis options are configured twice (last instance name wins) — call it onc…


## Changing this package
- Keep it provider-thin and dependency-free of other Pivot packages (auth caching depends on it, not the reverse).
- If you add features (sliding expiry, `GetOrSetAsync`, bulk ops), extend the interface carefully — `pivot-auth-caching` and consumers implement/mock it.
- `RedisCacheService` is internal; tests would need `InternalsVisibleTo` or go through DI.

Full skill with explanations and examples: `pivot-caching-redis/SKILL.md` in the installed skill folder.
