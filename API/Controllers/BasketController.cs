using ECommerce.Application.Contracts;
using ECommerce.Application.DTOs.BasketDtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{

    public class BasketController : APIBaseController
    {
        private readonly IBasketService _basketService;

        public BasketController(IBasketService basketService)
        {
            _basketService = basketService;
        }



        //Get :: BaseURL / api /Basket / {id}
        [HttpGet("{id}")]
        public async Task<ActionResult<BasketDto>>GetBasket(string id , CancellationToken ct )
        {
            var result = await _basketService.GetBasketAysnc(id , ct);
            return ToActionResult(result);
        }

        //Post :: BaseURL / api / Basket => Body

        [HttpPost]

        public async Task<ActionResult<BasketDto>> CreateOrUpdateBasket(BasketDto basket , CancellationToken ct)
        {
            var result = await _basketService.CreateOrUpdateBasketAysnc(basket, ct: ct);
            return ToActionResult(result);
        }

        // Delete :: BaseURL / api / Basket /{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>>DeleteBasket(string id , CancellationToken ct)
        {
            var result = await _basketService.DeleteBasketAysnc(id, ct);
            return ToActionResult(result);
        }


    }
}
