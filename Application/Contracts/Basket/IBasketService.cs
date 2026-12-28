using Application.Common;
using Application.Dtos.BasketDtos;
using Domain.Entities.Basket;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Contracts.Basket
{
    public interface IBasketService
    {
        //get basket 
        Task<Result<BasketDto>> GetBasketAsync(string basketId, CancellationToken ct = default); 
        // createorupdate
        Task<Result<BasketDto>> CreateOrUpdateBasketAsync(BasketDto basket,TimeSpan TTL = default, CancellationToken ct = default);
        // delete
        Task<Result<bool>> DeleteBasketAsync(string basketId, CancellationToken ct = default);
    }
}
