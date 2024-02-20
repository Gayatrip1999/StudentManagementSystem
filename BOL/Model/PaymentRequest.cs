using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BOL.Model
{
    public class PaymentRequest
    {
        //[Required]
        //public string Name { get; set; }
        //[Required]
        //public string Email { get; set; }
        //[Required]
        //public string PhoneNumber { get; set; }
        //[Required]
        //public string Address { get; set; }
        [Required]
        public decimal Amount { get; set; }
        [Required]
        public string currency { get; set; }
    }
}
