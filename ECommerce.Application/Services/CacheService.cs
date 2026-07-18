using ECommerce.Application.Contracts;
using ECommerce.Domin.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ECommerce.Application.Services
{
    public class CacheService : ICacheService
    {
        private readonly IChaceRepository _chaceRepository;

        // Connection Repo
        public CacheService(IChaceRepository chaceRepository)
        {
            _chaceRepository = chaceRepository;
        }


        public async Task<string?> GetDataAysnc(string cacheKey, CancellationToken ct = default)

        => await _chaceRepository.GetAysnc(cacheKey , ct);   
       

        public async Task SetDataAysnc(string cacheKey, object cacheValue, TimeSpan? TimeToLive = null, CancellationToken ct = default)
        {
            var jsonValue = JsonSerializer.Serialize(cacheValue , new JsonSerializerOptions()
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            await _chaceRepository.SetAysnc(cacheKey, jsonValue, TimeToLive, ct);
        }
    }
}
