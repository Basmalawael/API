using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domin.Entities.Products
{
    public class Product : BaseEntite<int>
    {
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string PictureUrl { get; set; } = default!;
        public decimal Price { get; set; }

        #region Navigation Property:
        public ProductBrand ProductBrand { get; set; }
        //FK
        public int BrandId { get; set; }


        public ProductType ProductType { get; set; }
        //Fk 
        public int TypeId { get; set; }

        #endregion


    }
}
