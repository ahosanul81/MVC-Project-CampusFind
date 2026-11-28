using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ESAD_CS_R72_M_06_MVC_D014.Models
{
    public class LostItem
    {
        public int LostItemId { get; set; }
        public string ItemName { get; set; }
        public int CategoryId { get; set; }
        public string Location { get; set; }
        public Color MajorColor { get; set; }
        public string ColorDescription { get; set; }


    }
}