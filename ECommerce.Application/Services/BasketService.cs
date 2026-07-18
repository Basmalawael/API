using AutoMapper;
using ECommerce.Application.Common;
using ECommerce.Application.Contracts;
using ECommerce.Application.DTOs.BasketDtos;
using ECommerce.Domin.Contracts;
using ECommerce.Domin.Entities.Basket;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Services
{
    public class BasketService : IBasketService
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IMapper _mapper;

        public BasketService(IBasketRepository basketRepository , IMapper mapper)
        {
           _basketRepository = basketRepository;
            _mapper = mapper;
        }
        public async Task<Result<BasketDto>> CreateOrUpdateBasketAysnc(BasketDto basket, TimeSpan? TimeToLive = null, CancellationToken ct = default)
        {
         var customerBasket = _mapper.Map<CustomerBasket>(basket);

         var basketResult = await _basketRepository.CreateOrUpdateBasketAysnc(customerBasket, TimeToLive , ct);

         return basketResult == null ? Result<BasketDto>.Fail(Error.Failure("Failed To Create or Update Basket"))
                : Result<BasketDto>.Ok(basket);
        }

        public async Task<Result<bool>> DeleteBasketAysnc(string basketId, CancellationToken ct = default)
        {

         var result = await _basketRepository.DeleteBasketAysnc(basketId, ct);
                              // true             :     false
           return result ?  Result<bool>.Ok(true) : Result<bool>.Fail(Error.Failure("Failed To Delete Basket"));

        }

        public async Task<Result<BasketDto>> GetBasketAysnc(string basketId, CancellationToken ct = default)
        {
            var basket = await _basketRepository.GetBasketAysnc(basketId , ct);

            return basket == null ? Result<BasketDto>.Fail(Error.Failure("Failed To Get Basket")) 

                : Result<BasketDto>.Ok(_mapper.Map<BasketDto>(basket));


        }
    }
}
