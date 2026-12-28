using Application.Contracts.Basket;
using Application.Dtos.BasketDtos;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.Basket
{
    public class BasketController(IBasketService basketService):ApiBaseController
    {
        [HttpGet("id")]
        public async Task<ActionResult<BasketDto>> GetBasket(string basketId,CancellationToken ct)
        {
            return ToActionResult(await basketService.GetBasketAsync(basketId, ct));
        }
        [HttpPost]
        public async Task<ActionResult<BasketDto>> CreateOrUpdateBasket(BasketDto basket, TimeSpan TTL, CancellationToken ct)
        {
            return ToActionResult(await basketService.CreateOrUpdateBasketAsync(basket, TTL, ct));
        }
        [HttpDelete("id")]
        public async Task<ActionResult<bool>> DeleteBasket(string basketId, CancellationToken ct)
        {
            return ToActionResult(await basketService.DeleteBasketAsync(basketId, ct));
        }
    }
}
