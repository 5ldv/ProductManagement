using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductManagement.Application.DTO_s
{
    public class AddServiceProviderDto
    {

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;
        [RegularExpression(@"^05\d{8}$", ErrorMessage = "Phone number must start with 05 and be exactly 10 digits.")]
        public string Phone { get; set; } = null!;

        [Required]
        [EmailAddress]
        [MaxLength(255)]
        public string Email { get; set; } = null!;

        [MaxLength(250)]
        public string Address { get; set; } = null!;
    }
}
