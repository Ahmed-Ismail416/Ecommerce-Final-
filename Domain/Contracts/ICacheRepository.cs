using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Contracts
{
    public interface ICacheRepository
    {
        Task<string?> GetAsync(string cacheKey, CancellationToken ct = default);
        Task SetAsync(string cachekey, string cacheValue, TimeSpan? TTL = default, CancellationToken ct = default);
    }
}
