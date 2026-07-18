using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domin.Entities.Products
{
    // Can Not Object : abstract 
    public abstract class BaseEntite<TKey>
    {
        public TKey Id { get; set; }
    }
}
