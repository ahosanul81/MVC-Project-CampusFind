using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CampusFind.Models.ViewModels
{
    public class FoundItemMatchVM
    {
        public FoundItem FoundItem { get; set; }
        public int MatchPercentage { get; set; } = 0;
    }
}