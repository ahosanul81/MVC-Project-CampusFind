using CampusFind.Models;
using CampusFind.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CampusFind.Controllers
{
    public class FoundItemController : Controller
    {
        CampusFindDbContext db = new CampusFindDbContext();
        // GET: FoundItem
        public ActionResult Index()
        {
            var categories = db.Categories.ToList();
            var colors = db.Colors.ToList();
            ViewBag.Colors = new SelectList(colors, "ColorId", "ColorName");
            ViewBag.Categories = new SelectList(categories, "CategoryId", "CategoryName");
            return View(db.FoundItems.ToList());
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
    }
}