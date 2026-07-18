using ECommerce.Domin.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domin.Entities.Orders
{
    public class DelivaryMethod : BaseEntite<int>
    {
        public string ShortName { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string DelivaryTime { get; set; } = default!;
        public decimal Price { get; set; }
        
    }
}
