using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Entity
{
    public class Address
    {
        public  int Id { get; set; }
        public string City { get; set; } = default!;
        public  string street { get; set; } = default!;
        public  string Country { get; set; } = default!;
        public  string FirstName  { get; set; } = default!;
        public  string LastName { get; set; } = default!;
        public  ApplicationUser User { get; set; }  // 1 To 1  طلما في عنوان يبقا في يوزر 
        public string UserId { get; set; } 


    }
}
