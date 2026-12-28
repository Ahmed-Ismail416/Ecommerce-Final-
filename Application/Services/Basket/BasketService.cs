using Application.Common;
using Application.Contracts.Basket;
using Application.Dtos.BasketDtos;
using AutoMapper;
using Domain.Contracts.Basket;
using Domain.Entities.Basket;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services.Basket
{
    public class BasketService: IBasketService
    {
        public IBasketRepository BasketRepository { get; }
        public IMapper Mapper { get; }
        public BasketService(IBasketRepository basketRepository, IMapper mapper)
        {
            BasketRepository = basketRepository;
            Mapper = mapper;
        }


        public async Task<Result<BasketDto>> CreateOrUpdateBasketAsync(BasketDto basket, TimeSpan TTL, CancellationToken ct)
        {
            var basketdto = Mapper.Map<CustomerBasket>(basket);
            var result = await BasketRepository.CreateOrUpdateBasketAsync(basketdto, (TTL == default) ? TimeSpan.FromDays(7) : TTL, ct);
            return result is null ? Error.NotFound("Basket.NotFound") 
                : Result<BasketDto>.Ok(Mapper.Map<BasketDto>(result));
        }

        public async Task<Result<bool>> DeleteBasketAsync(string basketId, CancellationToken ct)
        {
            return await BasketRepository.DeleteBasketAsync(basketId, ct);
        }

        public async Task<Result<BasketDto>> GetBasketAsync(string basketId, CancellationToken ct)
        {
            var result = await BasketRepository.GetBasketAsync(basketId, ct);
            return result is null ? Error.NotFound("Basket.NotFound")
                : Result<BasketDto>.Ok(Mapper.Map<BasketDto>(result));
        }
    }
}
