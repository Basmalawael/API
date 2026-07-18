using ECommerce.Application.Common;
using ECommerce.Application.DTOs.BasketDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Contracts
{
    public interface IBasketService
    {
        // 1 . Get :
        Task<Result<BasketDto>> GetBasketAysnc(string basketId, CancellationToken ct = default);
        // 2 . CreateOrUpdate :
        Task<Result<BasketDto>> CreateOrUpdateBasketAysnc(BasketDto basket, TimeSpan? TimeToLive = default, CancellationToken ct = default);
        // 1 . Delete :
        Task<Result<bool>> DeleteBasketAysnc(string basketId, CancellationToken ct = default);
    }
}
