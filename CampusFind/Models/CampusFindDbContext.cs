using Microsoft.AspNet.Identity.EntityFramework;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace CampusFind.Models
{
    public class CampusFindDbContext:DbContext
    {
        //public DbSet<Color> colors {  get; set; }
        //public DbSet<Category> Categories {  get; set; }
        //public DbSet<LostItem> LostItems {  get; set; }
        //public DbSet<FoundItem> FoundItems {  get; set; }
        //public DbSet<ItemColor> ItemColors {  get; set; }
        //public DbSet<ItemClaim> ItemClaims {  get; set; }

        public CampusFindDbContext() : base("DefaultConnection")
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Color> Colors { get; set; }
        public DbSet<LostItem> LostItems { get; set; }
        public DbSet<FoundItem> FoundItems { get; set; }
        public DbSet<ItemColor> ItemColors { get; set; }
        public DbSet<ItemClaim> ItemClaims { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ApplicationUser>().ToTable("AspNetUsers");

            modelBuilder.Ignore<IdentityUserLogin>();
            modelBuilder.Ignore<IdentityUserRole>();
            modelBuilder.Ignore<IdentityUserClaim>();
        }
    }
}