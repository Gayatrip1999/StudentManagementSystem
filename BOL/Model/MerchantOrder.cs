using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BOL.Model
{
    public class MerchantOrder
    {
        public string OrderId { get; set; }
        public string entity { get; set; }
        public string amount_paid { get; set; }
        public string amount_due { get; set; }
        public string receipt { get; set; }
        public string offer_id { get; set; }
        public string RazorpayKey { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; }
        //public string Name { get; set; }
        //public string Email { get; set; }
        //public string PhoneNumber { get; set; }
        //public string Address { get; set; }
        //public string Description { get; set; }
        public string status { get; set; }
        public string attempts { get; set; }
        public string created_at { get; set; }
    }
}
