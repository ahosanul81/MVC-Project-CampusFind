using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace CampusFind.Models
{
    public enum LostItemStatus
    {
        Lost =1,
        Found ,
        Claimed ,
        Delivered,
        Closed 
    }
    public class LostItem
    {
        public int LostItemId { get; set; }
        [Required, Display(Name = "Item Name")]
        public string ItemName { get; set; } 
        public string Description { get; set; } = string.Empty;

        [Required]
        public int CategoryId { get; set; }
        [ForeignKey("CategoryId")]
        public virtual Category Category { get; set; }


        public string Location { get; set; } = string.Empty;

        
        [Required, DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true), Display(Name = "Lost Date")]
        public DateTime LostDate { get; set; }



        [Required]
        public int MajorColorId { get; set; }

        [ForeignKey("MajorColorId")]
        public virtual Color Color { get; set; }


   
        public LostItemStatus Status { get; set; } = LostItemStatus.Lost;
        public string ImageUrl { get; set; } = String.Empty;

        [Required, StringLength(13), Display(Name ="Phone")]
        public string Phone { get; set; }

        public string ReportedUserId { get; set; }

        [ForeignKey("ReportedUserId")]
        public virtual ApplicationUser ApplicationUser { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }


        public virtual ICollection<ItemColor> ItemColors { get; set; } = new List<ItemColor>();
    }
}