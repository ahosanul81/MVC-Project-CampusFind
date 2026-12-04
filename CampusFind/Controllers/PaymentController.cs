using CampusFind.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CampusFind.Controllers
{
    public class PaymentController : Controller
    {
        // GET: Payment
        public ActionResult Index()
        {
            PaymentVM p = new PaymentVM()
            {
                FoundItemId = 1,
                ItemName = "Tecno Spark go 2",
                Amount = 20,
                Currency = "BDT"
            };
            
            return View(p);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public PartialViewResult MakePayment()
        {
            
            return PartialView("_PaymentSuccess");
        }
    }
}