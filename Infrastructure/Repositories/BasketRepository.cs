using Domain.Contracts.Basket;
using Domain.Entities.Basket;
using Microsoft.Extensions.Caching.Distributed;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Infrastructure.Repositories
{
    public class BasketRepository : IBasketRepository
    {
        public readonly IDatabase database;
        public BasketRepository(IConnectionMultiplexer connectionMultiplexer)
        {
            database = connectionMultiplexer.GetDatabase();
        }



        public async Task<bool> DeleteBasketAsync(string basketId, CancellationToken ct = default)
         => await database.KeyDeleteAsync(basketId);

        public async Task<CustomerBasket?> GetBasketAsync(string basketId, CancellationToken ct = default)
        {
            var data = await database.StringGetAsync(basketId);
            return data.IsNullOrEmpty ?null: JsonSerializer.Deserialize<CustomerBasket>((string)data!);
        }

        public async Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan? TTL = null , CancellationToken ct = default)
        {
            var created =await  database.StringSetAsync(basket.Id, JsonSerializer.Serialize(basket), TTL ?? TimeSpan.FromDays(7));
            return created ? basket : null;
        }
    }
}
