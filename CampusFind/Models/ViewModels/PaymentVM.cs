using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CampusFind.Models.ViewModels
{
    public class PaymentVM
    {
        public int FoundItemId { get; set; }
        public string ItemName { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "BDT";

    }
}