using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.DTOs.Identity
{
    public class RegisterDto
    {
        // 1 . Dto   2. Services 


        [Required (ErrorMessage = "Email Is Required")]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "Password Is Required")]
        public string Password { get; set; } = default!;

        [Required(ErrorMessage = "DisplayName Is Required")]
        public string DisplayName { get; set; } = default!;

        public string? PhoneNumber { get; set; } = default!;

        public string UserName { get; set; }
    }
}
