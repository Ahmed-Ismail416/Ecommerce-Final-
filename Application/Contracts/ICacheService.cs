using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Contracts
{
    public interface ICacheService
    {
        Task<string?> GetDataAsync(string cacheKey, CancellationToken ct = default);
        Task SetDataAsync(string cacheKey, object cacheValue, TimeSpan? TTL = default, CancellationToken ct = default);
    }
}
