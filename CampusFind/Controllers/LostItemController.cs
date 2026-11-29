using CampusFind.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CampusFind.Controllers
{
    public class LostItemController : Controller
    {
        // GET: LostItem
        public ActionResult Index(string search, int? categoryId, LostItemStatus? status, string sort = "newest")
        {
            var demoCategories = new List<Category>
            {
                new Category { CategoryId = 1, CategoryName = "Electronics" },
                new Category { CategoryId = 2, CategoryName = "Bags & Backpacks" },
                new Category { CategoryId = 3, CategoryName = "ID & Documents" },
                new Category { CategoryId = 4, CategoryName = "Accessories" }
            };

            var demoItems = new List<LostItem>
            {
                new LostItem
                {
                    LostItemId = 101,
                    ItemName = "Dell Inspiron 15 Laptop",
                    Description = "Silver laptop inside a dark sleeve with a small campus sticker on the lid.",
                    CategoryId = 1,
                    Category = demoCategories[0],
                    Location = "Central Library, 2nd Floor",
                    LostDate = DateTime.Today.AddDays(-2),
                    MajorColor = new Color { ColorId = 1, ColorName = "Silver" },
                    Status = LostItemStatus.Lost,
                    ImageUrl = "",
                    Phone = "+8801711000001",
                    ReportedUserId = "user-1",
                    ApplicationUser = new ApplicationUser { Id = "user-1", UserName = "rahim.cse@campus.edu" },
                    CreatedAt = DateTime.UtcNow.AddDays(-2)
                },
                new LostItem
                {
                    LostItemId = 102,
                    ItemName = "Canvas Backpack",
                    Description = "Contains two notebooks, a scientific calculator, and a steel water bottle.",
                    CategoryId = 2,
                    Category = demoCategories[1],
                    Location = "Science Building, Room 304",
                    LostDate = DateTime.Today.AddDays(-4),
                    MajorColor = new Color { ColorId = 2, ColorName = "Purple" },
                    Status = LostItemStatus.Found,
                    ImageUrl = "",
                    Phone = "+8801711000002",
                    ReportedUserId = "user-2",
                    ApplicationUser = new ApplicationUser { Id = "user-2", UserName = "nusrat.eee@campus.edu" },
                    CreatedAt = DateTime.UtcNow.AddDays(-4)
                },
                new LostItem
                {
                    LostItemId = 103,
                    ItemName = "Student ID Card & Lanyard",
                    Description = "Lanyard has a metallic clip and a small key attached.",
                    CategoryId = 3,
                    Category = demoCategories[2],
                    Location = "Student Cafeteria",
                    LostDate = DateTime.Today.AddDays(-1),
                    MajorColor = new Color { ColorId = 3, ColorName = "White" },
                    Status = LostItemStatus.Lost,
                    ImageUrl = "",
                    Phone = "+8801711000003",
                    ReportedUserId = "user-3",
                    ApplicationUser = new ApplicationUser { Id = "user-3", UserName = "tanvir.bba@campus.edu" },
                    CreatedAt = DateTime.UtcNow.AddDays(-1)
                },
                new LostItem
                {
                    LostItemId = 104,
                    ItemName = "Wireless Earbuds Case",
                    Description = "Compact charging case with a minor scratch on the front hinge.",
                    CategoryId = 4,
                    Category = demoCategories[3],
                    Location = "Auditorium Lobby",
                    LostDate = DateTime.Today.AddDays(-6),
                    MajorColor = new Color { ColorId = 4, ColorName = "Black" },
                    Status = LostItemStatus.Delivered,
                    ImageUrl = "",
                    Phone = "+8801711000004",
                    ReportedUserId = "user-4",
                    ApplicationUser = new ApplicationUser { Id = "user-4", UserName = "mehedi.arch@campus.edu" },
                    CreatedAt = DateTime.UtcNow.AddDays(-6)
                }
            };

            var query = demoItems.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                string term = search.Trim().ToLower();
                query = query.Where(x =>
                    (!string.IsNullOrEmpty(x.ItemName) && x.ItemName.ToLower().Contains(term)) ||
                    (!string.IsNullOrEmpty(x.Description) && x.Description.ToLower().Contains(term)) ||
                    (!string.IsNullOrEmpty(x.Location) && x.Location.ToLower().Contains(term)));
            }

            if (categoryId.HasValue)
            {
                query = query.Where(x => x.CategoryId == categoryId.Value);
            }

            if (status.HasValue)
            {
                query = query.Where(x => x.Status == status.Value);
            }

            switch (sort)
            {
                case "lost_desc":
                    query = query.OrderByDescending(x => x.LostDate);
                    break;
                case "lost_asc":
                    query = query.OrderBy(x => x.LostDate);
                    break;
                case "name_asc":
                    query = query.OrderBy(x => x.ItemName);
                    break;
                default:
                    query = query.OrderByDescending(x => x.CreatedAt);
                    break;
            }

            ViewBag.Categories = demoCategories;
            return View(query.ToList());
        }


        public ActionResult Create()
        {
            var demoCategories = new List<Category>
            {
                new Category { CategoryId = 1, CategoryName = "Electronics" },
                new Category { CategoryId = 2, CategoryName = "Bags & Backpacks" },
                new Category { CategoryId = 3, CategoryName = "ID & Documents" },
                new Category { CategoryId = 4, CategoryName = "Accessories" }
            };
            ViewBag.Categories = new SelectList(demoCategories, "CategoryId", "CategoryName");
            return View();
        }
    }
}