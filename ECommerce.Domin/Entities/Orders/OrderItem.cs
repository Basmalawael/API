using ECommerce.Domin.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domin.Entities.Orders
{
    public class OrderItem : BaseEntite<int>
    {
        public ProductItemOrder Product { get; set; } // Object 
        public decimal Price { get ; set; }
        public int Quantity { get ; set; }
    }
}
