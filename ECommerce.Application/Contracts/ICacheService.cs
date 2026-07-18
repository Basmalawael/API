using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Contracts
{
    public interface ICacheService
    {
       Task<string?> GetDataAysnc(string cacheKey , CancellationToken ct =default);
       Task SetDataAysnc(string cacheKey , object cacheValue , TimeSpan?TimeToLive = default ,CancellationToken ct = default);
    }
}
