using CampusFind.Models;
using CampusFind.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
namespace CampusFind.Controllers
{
    public class LostItemController : Controller
    {
        
        CampusFindDbContext db = new CampusFindDbContext();
        // GET: LostItem
        public ActionResult Index(string search, int? categoryId, LostItemStatus? status, string sort = "newest")
        {
            var items = db.LostItems
                .Include(i => i.Category)
                .Include(i => i.Color)
                .Include(i => i.ItemColors.Select(ic => ic.Color))
                .AsQueryable();

            // 1. Search by Item Name or Location
            if (!string.IsNullOrWhiteSpace(search))
            {
                string term = search.Trim().ToLower();
                items = items.Where(i =>
                    ( i.ItemName.ToLower().Contains(term)) ||
                    ( i.Location.ToLower().Contains(term))
                );
            }

            // 2. Filter by Category
            if (categoryId.HasValue)
            {
                items = items.Where(i => i.CategoryId == categoryId.Value);
            }

            // 3. Filter by Status
            if (status.HasValue)
            {
                items = items.Where(i => i.Status == status.Value);
            }

            // 4. Sort
            switch (sort)
            {
                case "lost_desc":
                    items = items.OrderByDescending(i => i.LostDate);
                    break;
                case "lost_asc":
                    items = items.OrderBy(i => i.LostDate);
                    break;
                case "name_asc":
                    items = items.OrderBy(i => i.ItemName);
                    break;
                default: 
                    items = items.OrderByDescending(i => i.LostItemId);
                    break;
            }

            ViewBag.Categories = db.Categories.OrderBy(c => c.CategoryName).ToList();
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
        public ActionResult Create(LostItemVM lvm)
        {
            if (ModelState.IsValid)
            {
                LostItem l = new LostItem()
                {
                    ItemName = lvm.ItemName,
                    Description = lvm.Description,
                    CategoryId = lvm.CategoryId,
                    Location = lvm.Location,
                    LostDate = lvm.LostDate,
                    MajorColorId = lvm.MajorColorId,
                    Phone = lvm.Phone
                };
                if (lvm.ImageFile != null)
                {
                    string filePath = "~/Images/" + DateTime.Now.Ticks.ToString() + Path.GetExtension(lvm.ImageFile.FileName);
                    l.ImageUrl = filePath;
                    lvm.ImageFile.SaveAs(Server.MapPath(filePath));
                }
                db.LostItems.Add(l);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Categories = new SelectList(db.Categories, "CategoryId", "CategoryName", lvm.CategoryId);
            ViewBag.Colors = new SelectList(db.Colors, "ColorId", "ColorName", lvm.MajorColorId);

            return View(lvm);
        }


        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return HttpNotFound();
            }
            List<FoundItemMatchVM> foundMatches = new List<FoundItemMatchVM>();
            LostItem lostItem = db.LostItems
                .Where(l => l.LostItemId == id)
                .Include(x => x.Category)
                .Include(x => x.Color)
                .Include(x => x.ItemColors.Select(ic => ic.Color))
                .FirstOrDefault();
            if (lostItem == null)
            {
                return HttpNotFound();
            }
            List<FoundItem> candidateFoundItems = db.FoundItems
                .Include(f => f.Category)
                .Include(f => f.Color)
                .Include(f => f.ItemColors.Select(ic => ic.Color))
                .Where(f => f.CategoryId == lostItem.CategoryId && f.Status == FoundItemStatus.Found)
                .ToList();

            var matches = candidateFoundItems
                .Select(f => new FoundItemMatchVM
                {
                    FoundItem = f,
                    MatchPercentage = CalculateMatchPercentage(lostItem, f)
                })
                .Where(m => m.MatchPercentage >= 40)
                .OrderByDescending(m => m.MatchPercentage)
                .ToList();
            var viewModel = new LostItemDetailsVM
            {
                LostItem = lostItem,
                MatchingFoundItems = matches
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