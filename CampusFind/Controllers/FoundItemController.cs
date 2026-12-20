using CampusFind.Models;
using CampusFind.Models.ViewModels;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
namespace CampusFind.Controllers
{
    public class FoundItemController : Controller
    {
        
        CampusFindDbContext db = new CampusFindDbContext();
        private object fItems;
        // GET: FoundItem

        public ActionResult FoundItemReport()
        {
            ReportDocument rptDoc = new ReportDocument();
            string reportPath = Server.MapPath("~/Reports/FoundItem.rpt");
            rptDoc.Load(reportPath);
            rptDoc.SetDataSource(fItems);
            Response.Buffer = false;
            Response.ClearContent();
            Response.ClearHeaders();
            Stream stream = rptDoc.ExportToStream(ExportFormatType.PortableDocFormat);
            stream.Seek(0, SeekOrigin.Begin);
            return File(stream, "Application/pdf");
        }

        public ActionResult Index(string search, int? categoryId, int? colorId, DateTime? foundDate)
        {
            var categories = db.Categories.OrderBy(c => c.CategoryName).ToList();
            var colors = db.Colors.OrderBy(c => c.ColorName).ToList();

            ViewBag.Categories = new SelectList(categories, "CategoryId", "CategoryName", categoryId);
            ViewBag.Colors = new SelectList(colors, "ColorId", "ColorName", colorId);

            var items = db.FoundItems
                .Include(c => c.Category)
                .Include(c => c.Color)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                string term = search.Trim().ToLower();
                items = items.Where(i =>
                    (i.ItemName != null && i.ItemName.ToLower().Contains(term)) ||
                    (i.Location != null && i.Location.ToLower().Contains(term))
                );
            }

            if (categoryId.HasValue)
            {
                items = items.Where(i => i.CategoryId == categoryId.Value);
            }

            if (colorId.HasValue)
            {
                items = items.Where(i => i.MajorColorId == colorId.Value);
            }

            if (foundDate.HasValue)
            {
                DateTime targetDate = foundDate.Value.Date;
                items = items.Where(i => DbFunctions.TruncateTime(i.FoundDate) == targetDate);
            }

            items = items.OrderByDescending(i => i.FoundItemId);

            return View(items.ToList());
        }


        public ActionResult Create()
        {
            
            var categories = db.Categories.ToList();
            var colors = db.Colors.ToList();
            ViewBag.Categories = new SelectList(categories, "CategoryId", "CategoryName");
            ViewBag.Colors = new SelectList(colors, "colorId", "colorName");
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(FoundItemVM fvm)
        {
            if (ModelState.IsValid)
            {
                FoundItem f = new FoundItem()
                {
                    ItemName = fvm.ItemName,
                    Description = fvm.Description,
                    CategoryId = fvm.CategoryId,
                    Location = fvm.Location,
                    FoundDate = fvm.FoundDate,
                    MajorColorId = fvm.MajorColorId,
                    Phone = fvm.Phone
                };
                if (fvm.ImageFile != null)
                {
                    string filePath = "~/Images/" + DateTime.Now.Ticks.ToString() + Path.GetExtension(fvm.ImageFile.FileName);
                    f.ImageUrl = filePath;
                    fvm.ImageFile.SaveAs(Server.MapPath(filePath));
                }
                db.FoundItems.Add(f);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Categories = new SelectList(db.Categories, "CategoryId", "CategoryName", fvm.CategoryId);
            ViewBag.Colors = new SelectList(db.Colors, "ColorId", "ColorName", fvm.MajorColorId);

            return View(fvm);
        }


        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return HttpNotFound();
            }

            FoundItem foundItem = db.FoundItems
                .Where(f => f.FoundItemId == id)
                .Include(x => x.Category)
                .Include(x => x.Color)
                .Include(x => x.ItemColors.Select(ic => ic.Color))
                .FirstOrDefault();

            if (foundItem == null)
            {
                return HttpNotFound();
            }

            List<LostItem> candidateLostItems = db.LostItems
                .Include(l => l.Category)
                .Include(l => l.Color)
                .Include(l => l.ItemColors.Select(ic => ic.Color))
                .Where(l => l.CategoryId == foundItem.CategoryId && l.Status == LostItemStatus.Lost)
                .ToList();

            var matches = candidateLostItems
                .Select(l => new LostItemMatchVM
                {
                    LostItem = l,
                    MatchPercentage = CalculateMatchPercentage(l, foundItem)
                })
                .Where(m => m.MatchPercentage >= 40)
                .OrderByDescending(m => m.MatchPercentage)
                .ToList();

            var viewModel = new FoundItemDetailsVM
            {
                FoundItem = foundItem,
                MatchingLostItems = matches
            };

            return View(viewModel);
        }

        private int CalculateMatchPercentage(LostItem lost, FoundItem found)
        {
            int score = 0;

            if (lost.CategoryId == found.CategoryId)
                score += 30;

            if (lost.MajorColorId == found.MajorColorId)
                score += 30;

            if (!string.IsNullOrWhiteSpace(lost.Location) && !string.IsNullOrWhiteSpace(found.Location) &&
                (found.Location.IndexOf(lost.Location, StringComparison.OrdinalIgnoreCase) >= 0 ||
                 lost.Location.IndexOf(found.Location, StringComparison.OrdinalIgnoreCase) >= 0))
            {
                score += 20;
            }

            double daysDiff = (found.FoundDate.Date - lost.LostDate.Date).TotalDays;
            if (daysDiff >= 0 && daysDiff <= 7)
                score += 20;

            return score;
        }
    }
}