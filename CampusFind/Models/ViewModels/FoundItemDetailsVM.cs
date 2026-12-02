using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CampusFind.Models.ViewModels
{
    public class FoundItemDetailsVM
    {
      
            public FoundItem FoundItem { get; set; }
            public List<LostItemMatchVM> MatchingLostItems { get; set; } = new List<LostItemMatchVM>();
    }
}