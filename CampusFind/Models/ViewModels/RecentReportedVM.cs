using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace CampusFind.Models.ViewModels
{
    public class RecentReportedVM
    {
        public string ItemName { get; set; }
        public string Category { get; set; }
        public string Location { get; set; } = string.Empty;
        public string Color { get; set; }
        public string Status { get; set; } 
        public string ImageUrl { get; set; } = String.Empty;
        public string Phone { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<ItemColor> ItemColors { get; set; } = new List<ItemColor>();
    }
}