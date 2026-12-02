using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CampusFind.Models.ViewModels
{
    public class LostItemDetailsVM
    {
        public LostItem LostItem { get; set; }
        public List<FoundItemMatchVM> MatchingFoundItems { get; set; } = new List<FoundItemMatchVM>();
    }
}