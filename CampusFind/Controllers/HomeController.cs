using CampusFind.Models;
using CampusFind.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
namespace CampusFind.Controllers
{
    public class HomeController : Controller
    {
        CampusFindDbContext db = new CampusFindDbContext();
        public ActionResult Index()
        {
            var lostItems = db.LostItems
                                .Include(x => x.Category)
                                .Include(x => x.Color)
                                .Include(x => x.ItemColors)
                                .OrderByDescending(x => x.CreatedAt)
                                .Take(2)
                                .ToList();

            var foundItems = db.FoundItems
                                .Include(x => x.Category)
                                .Include(x => x.Color)
                                .Include(x => x.ItemColors)
                                .OrderByDescending(x => x.CreatedAt)
                                .Take(2)
                                .ToList();
          
            List<RecentReportedVM> r = new List<RecentReportedVM>();
            int maxCount = Math.Max(lostItems.Count, foundItems.Count);

            for (int i = 0; i < maxCount; i++)
            {
                if (i < lostItems.Count)
                {
                    var lost = lostItems[i];
                    r.Add(new RecentReportedVM
                    {
                        ItemName = lost.ItemName,
                        Category = lost.Category != null ? lost.Category.CategoryName : string.Empty,
                        Location = lost.Location ?? string.Empty,
                        Color = lost.Color != null ? lost.Color.ColorName : string.Empty,
                        Status = lost.Status.ToString(),
                        ImageUrl = lost.ImageUrl ?? string.Empty,
                        Phone = lost.Phone,
                        CreatedAt = lost.CreatedAt,
                        ItemColors = lost.ItemColors ?? new List<ItemColor>()
                    });
                }

                if (i < foundItems.Count)
                {
                    var found = foundItems[i];
                    r.Add(new RecentReportedVM
                    {
                        ItemName = found.ItemName,
                        Category = found.Category != null ? found.Category.CategoryName : string.Empty,
                        Location = found.Location ?? string.Empty,
                        Color = found.Color != null ? found.Color.ColorName : string.Empty,
                        Status = found.Status.ToString(),
                        ImageUrl = found.ImageUrl ?? string.Empty,
                        Phone = found.Phone,
                        CreatedAt = found.CreatedAt,
                        ItemColors = found.ItemColors ?? new List<ItemColor>()
                    });
                }
            }
            ViewBag.RecentReports = r;
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}