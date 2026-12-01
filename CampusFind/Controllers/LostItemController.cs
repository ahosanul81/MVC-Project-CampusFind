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
                        .OrderByDescending(i => i.LostItemId)
                        .ToList();
            var categories = db.Categories.ToList();
            ViewBag.Categories = categories;
            return View(items);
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
    }
}