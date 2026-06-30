using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domin.Entities.Products
{
    public class ProductType : BaseEntite<int>
    {
        //Int Id 
        public string Name { get; set; } = default!;
    }
}
