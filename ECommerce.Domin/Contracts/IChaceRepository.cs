using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domin.Contracts
{
    public interface IChaceRepository
    {
        // Get Chace : هترجعلي 
        Task<string?> GetAysnc(string chaceKey, CancellationToken ct = default);


        //Set Chace :
        Task SetAysnc(string cacheKey, string cacheValue, TimeSpan? TimeToLive = default, CancellationToken ct = default);
    }
}
