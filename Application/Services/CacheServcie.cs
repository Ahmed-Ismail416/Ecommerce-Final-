using Application.Contracts;
using Domain.Contracts;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Application.Services
{
    internal class CacheServcie(ICacheRepository _cacheRepsotiroy) : ICacheService
    {
        public async Task<string?> GetDataAsync(string cacheKey, CancellationToken ct = default)
            => await _cacheRepsotiroy.GetAsync(cacheKey, ct);

        public async Task SetDataAsync(string cacheKey, object cacheValue, TimeSpan? TTL = null, CancellationToken ct = default)
         => await _cacheRepsotiroy.SetAsync(cacheKey, JsonSerializer.Serialize(cacheValue), TTL, ct);
    }
}
