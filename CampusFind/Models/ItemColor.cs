using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace CampusFind.Models
{
    public class ItemColor
    {
        public int ItemColorId { get; set; }
        public int? LostItemId { get; set; }
        public int? FoundItemId { get; set; }
        [Required]
        public int ColorId { get; set; }

        // navigation
        [ForeignKey("LostItemId")]
        public virtual LostItem LostItem {  get; set; }
        [ForeignKey("FoundItemId")]
        public virtual FoundItem FoundItem {  get; set; }
        [ForeignKey("ColorId")]
        public virtual Color Color {  get; set; }

    }
}