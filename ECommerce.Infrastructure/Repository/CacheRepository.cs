using ECommerce.Domin.Contracts;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Storage;
using StackExchange.Redis;
using IDatabase = StackExchange.Redis.IDatabase;


namespace ECommerce.Infrastructure.Repository
{
    public class CacheRepository : IChaceRepository
    {
        private readonly IDatabase _database;
        public CacheRepository(IConnectionMultiplexer connection )
        {
            _database = connection.GetDatabase();
        }
        // هي اللي هترجعلي  <<Get>>
        public async Task<string?> GetAysnc(string chaceKey, CancellationToken ct = default)
        {
            var value = await _database.StringGetAsync(chaceKey);

            return value.IsNullOrEmpty ? null : value.ToString();
            
            //  حولنا ل علشان الداتا بتبقا جايه جسون لازم نحولها ل string
        }
        //     بحط 
        public  Task SetAysnc(string cacheKey, string cacheValue, TimeSpan? TimeToLive = null, CancellationToken ct = default)
        {
            return  _database.StringSetAsync(cacheKey , cacheValue , TimeToLive ?? TimeSpan.FromDays(2));
        }
    }
}
