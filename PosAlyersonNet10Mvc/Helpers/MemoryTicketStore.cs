using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Caching.Memory;

namespace PosAlyersonNet10Mvc.Helpers;

public class MemoryTicketStore : ITicketStore
{
    private readonly IMemoryCache _cache;
    private const string KeyPrefix = "AuthTicket-";

    public MemoryTicketStore(IMemoryCache cache)
    {
        _cache = cache;
    }

    public async Task<string> StoreAsync(AuthenticationTicket ticket)
    {
        var key = KeyPrefix + Guid.NewGuid().ToString("N");
        await RenewAsync(key, ticket);
        return key;
    }

    public Task RenewAsync(string key, AuthenticationTicket ticket)
    {
        var options = new MemoryCacheEntryOptions
        {
            AbsoluteExpiration = ticket.Properties.ExpiresUtc,
            SlidingExpiration = TimeSpan.FromHours(1),
            Priority = CacheItemPriority.NeverRemove
        };

        var bytes = SerializeTicket(ticket);
        _cache.Set(key, bytes, options);
        return Task.CompletedTask;
    }

    public Task<AuthenticationTicket?> RetrieveAsync(string key)
    {
        _cache.TryGetValue(key, out byte[]? bytes);
        var ticket = bytes != null ? DeserializeTicket(bytes) : null;
        return Task.FromResult(ticket);
    }

    public Task RemoveAsync(string key)
    {
        _cache.Remove(key);
        return Task.CompletedTask;
    }

    private static byte[] SerializeTicket(AuthenticationTicket ticket)
        => TicketSerializer.Default.Serialize(ticket);

    private static AuthenticationTicket? DeserializeTicket(byte[] bytes)
        => TicketSerializer.Default.Deserialize(bytes);
}

