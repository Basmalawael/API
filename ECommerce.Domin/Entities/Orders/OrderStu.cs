using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domin.Entities.Orders
{
    public enum OrderStu
    {
        Pending = 1 , 
        PaymentReceived = 2, 
        PaymentFailed
    }
}
