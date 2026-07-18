using ECommerce.Domin.Entities.Basket;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domin.Contracts
{
    public interface IBasketRepository
    {
        // 3 Mehod 
        // 1 Get :

        Task<CustomerBasket?> GetBasketAysnc(string basketId, CancellationToken ct = default);

        // 2 Create OR Update :
        Task<CustomerBasket?> CreateOrUpdateBasketAysnc(CustomerBasket basket , TimeSpan ? TimeToLive = default ,CancellationToken ct = default);


        // 3 Delete :

        Task<bool> DeleteBasketAysnc(string basketId , CancellationToken ct = default);

    }
}
