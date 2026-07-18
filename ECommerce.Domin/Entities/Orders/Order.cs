using ECommerce.Domin.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domin.Entities.Orders
{
    public class Order : BaseEntite<Guid>
    {
        public Order() // EF Core
        {
            
        }

        public Order(string buyerEmail, OrderAddress shippingAddress, 
            ICollection<OrderItem> items, DelivaryMethod delivaryMethod, decimal subTotal)
        {
            BuyerEmail = buyerEmail;
            ShippingAddress = shippingAddress;
            Items = items;
            DelivaryMethod = delivaryMethod;
            SubTotal = subTotal;
        }

        public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.Now;
        public OrderStu Status { get; set; } = OrderStu.Pending;

        public string BuyerEmail { get; set; } = default!;
      
        public OrderAddress ShippingAddress { get; set; } = default!;
        public ICollection<OrderItem> Items { get; set; } = [];  // Relation 
        public DelivaryMethod DelivaryMethod { get; set; }
        public decimal SubTotal { get; set; }

        public int DelivaryMethodId { get; set; } //fk 

        public decimal GetTotal()
        => SubTotal + (DelivaryMethod ? .Price ?? 0);

    }
}
