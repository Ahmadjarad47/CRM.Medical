using StackExchange.Redis;

namespace CRM.Medical.RealTime.Infrastructure.Redis;

/// <summary>Keeps each online user's roles as one comma-separated Redis value.</summary>
public sealed class RedisUserRolesStore(IConnectionMultiplexer mux)
{
    private readonly IDatabase _db = mux.GetDatabase();

    public async Task<IReadOnlyList<string>?> GetAsync(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return null;

        return Parse(await _db.StringGetAsync(PresenceRedisKeys.UserRolesMarker(userId)).ConfigureAwait(false));
    }

    public async Task<IReadOnlyDictionary<string, IReadOnlyList<string>?>> GetManyAsync(IReadOnlyCollection<string> userIds)
    {
        var distinct = userIds
            .Where(static id => !string.IsNullOrWhiteSpace(id))
            .Distinct(StringComparer.Ordinal)
            .ToArray();
        if (distinct.Length == 0)
            return new Dictionary<string, IReadOnlyList<string>?>(StringComparer.Ordinal);

        var batch = _db.CreateBatch();
        var tasks = distinct.Select(id => batch.StringGetAsync(PresenceRedisKeys.UserRolesMarker(id))).ToArray();
        batch.Execute();
        var values = await Task.WhenAll(tasks).ConfigureAwait(false);

        return distinct
            .Zip(values)
            .ToDictionary(pair => pair.First, pair => Parse(pair.Second), StringComparer.Ordinal);
    }

    /// <summary>Adds the roles to the stored ones and returns the full set.</summary>
    public async Task<IReadOnlyList<string>> MergeAsync(string userId, IReadOnlyCollection<string> incomingRoles)
    {
        var existing = await GetAsync(userId).ConfigureAwait(false) ?? [];
        var merged = existing
            .Concat(incomingRoles)
            .Where(role => !string.IsNullOrWhiteSpace(role))
            .Select(role => role.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Order(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (merged.Count > 0)
            await _db.StringSetAsync(PresenceRedisKeys.UserRolesMarker(userId), string.Join(',', merged)).ConfigureAwait(false);
        return merged;
    }

    /// <summary>Forgets the user's roles and returns what was stored.</summary>
    public async Task<IReadOnlyList<string>> RemoveAsync(string userId)
    {
        var roles = await GetAsync(userId).ConfigureAwait(false);
        await _db.KeyDeleteAsync(PresenceRedisKeys.UserRolesMarker(userId)).ConfigureAwait(false);
        return roles ?? [];
    }

    private static IReadOnlyList<string>? Parse(RedisValue value)
    {
        if (value.IsNullOrEmpty)
            return null;

        var roles = value.ToString()
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return roles.Length == 0 ? null : roles;
    }
}
