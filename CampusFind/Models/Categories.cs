using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ESAD_CS_R72_M_06_MVC_D014.Models
{
    public class Categories
    {
        public int CategoryId { get; set; }
        [Required, StringLength(50), Display(Name ="Category Name")]
        public string CategoryName { get; set; }
    }
}