using Domain.Contracts;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    internal class CacheRepository : ICacheRepository
    {
        public readonly IDatabase _database;
        public CacheRepository(IConnectionMultiplexer connection)
        {
            _database = connection.GetDatabase();
        }
        public async Task<string?> GetAsync(string casheKey, CancellationToken ct = default)
        {
            var data = await _database.StringGetAsync(casheKey);
            return data.IsNullOrEmpty ? null : data.ToString();
        }

        public async Task SetAsync(string cachekey, string cacheValue, TimeSpan? TTL = null, CancellationToken ct = default)
        {
            await _database.StringSetAsync(cachekey, cacheValue, TTL ?? TimeSpan.FromSeconds(7));
        }
    }
}
