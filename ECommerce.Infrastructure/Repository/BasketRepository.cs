using ECommerce.Domin.Contracts;
using ECommerce.Domin.Entities.Basket;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Repository
{
    public class BasketRepository : IBasketRepository
    {
        // Connection DataBase : >> Redis DataBase 
        private readonly IDatabase _database;
        public BasketRepository(IConnectionMultiplexer connection)
        {
            _database = connection.GetDatabase(); 
            // Get DataBase  اللي جواه ال Redis 
        }

        public async Task<CustomerBasket?> CreateOrUpdateBasketAysnc(CustomerBasket basket, TimeSpan? TimeToLive = null, CancellationToken ct = default)
        {
            // Redis Read json only :
            var value = JsonSerializer.Serialize(basket);  // Json 
            var result = await _database.StringSetAsync(basket.Id, value, TimeToLive ?? TimeSpan.FromDays(7));
            return result ? basket : null;
        }

        public async Task<bool> DeleteBasketAysnc(string basketId, CancellationToken ct = default)
        {
            return await _database.KeyDeleteAsync(basketId);
        }

        public async Task<CustomerBasket?> GetBasketAysnc(string basketId, CancellationToken ct = default)
        {
            var basket = await _database.StringGetAsync(basketId);
            return basket.IsNullOrEmpty ? null : JsonSerializer.Deserialize<CustomerBasket>(basket!);
        }
    }
}
