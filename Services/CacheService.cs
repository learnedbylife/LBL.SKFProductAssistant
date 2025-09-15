using Microsoft.Extensions.Configuration;
using SKFProductAssistant.Services.Interfaces;
using StackExchange.Redis;

namespace SKFProductAssistant.Services
{
    public class CacheService: ICacheService
    {
        private readonly IDatabase _db;

        public CacheService(IConfiguration configuration)
        {
            string? connString = configuration["RedisConnectionString"];
            ConnectionMultiplexer muxer = ConnectionMultiplexer.Connect(connString);
            _db = muxer.GetDatabase();
        }

        public async Task<string> GetOrSetAsync(string key, Func<Task<string>> valueFactory, TimeSpan? expiry = null)
        {
            RedisValue cached = await _db.StringGetAsync(key);
            if (cached.HasValue) return cached.ToString();

            string value = await valueFactory();
            await _db.StringSetAsync(key, value, expiry ?? TimeSpan.FromMinutes(1));
            return value;
        }
    }
}
