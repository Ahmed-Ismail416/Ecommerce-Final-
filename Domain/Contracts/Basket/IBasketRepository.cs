using Domain.Entities.Basket;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Contracts.Basket
{
    public interface IBasketRepository
    {
        //Get Basket By Id , return basket or null if not found
        Task<CustomerBasket?> GetBasketAsync(string basketId, CancellationToken ct = default);
        //Update or Create Basket
        Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket basket,TimeSpan? TTL = null, CancellationToken ct = default);
        //Delete Basket By Id
        Task<bool> DeleteBasketAsync(string basketId, CancellationToken ct = default);

    }
}
