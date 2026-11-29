namespace CampusFind.Migrations.CampusFind
{
    using global::CampusFind.Models;
    using Microsoft.Ajax.Utilities;
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ScriptCampusFInd1 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Categories",
                c => new
                    {
                        CategoryId = c.Int(nullable: false, identity: true),
                        CategoryName = c.String(nullable: false, maxLength: 50),
                    })
                .PrimaryKey(t => t.CategoryId);
            
            CreateTable(
                "dbo.Colors",
                c => new
                    {
                        ColorId = c.Int(nullable: false, identity: true),
                        ColorName = c.String(),
                    })
                .PrimaryKey(t => t.ColorId);
            
            CreateTable(
                "dbo.FoundItems",
                c => new
                    {
                        FoundItemId = c.Int(nullable: false, identity: true),
                        ItemName = c.String(nullable: false),
                        Description = c.String(),
                        CategoryId = c.Int(nullable: false),
                        Location = c.String(nullable: false),
                        FoundDate = c.DateTime(nullable: false),
                        Status = c.Int(nullable: false),
                        ImageUrl = c.String(),
                        Phone = c.String(nullable: false, maxLength: 13),
                        ReportedUserId = c.String(maxLength: 128),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        MajorColor_ColorId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.FoundItemId)
                .ForeignKey("dbo.AspNetUsers", t => t.ReportedUserId)
                .ForeignKey("dbo.Categories", t => t.CategoryId, cascadeDelete: true)
                .ForeignKey("dbo.Colors", t => t.MajorColor_ColorId, cascadeDelete: true)
                .Index(t => t.CategoryId)
                .Index(t => t.ReportedUserId)
                .Index(t => t.MajorColor_ColorId);
            
            
            
            CreateTable(
                "dbo.ItemColors",
                c => new
                    {
                        ItemColorId = c.Int(nullable: false, identity: true),
                        LostItemId = c.Int(),
                        FoundItemId = c.Int(),
                        ColorId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ItemColorId)
                .ForeignKey("dbo.Colors", t => t.ColorId, cascadeDelete: true)
                .ForeignKey("dbo.FoundItems", t => t.FoundItemId)
                .ForeignKey("dbo.LostItems", t => t.LostItemId)
                .Index(t => t.LostItemId)
                .Index(t => t.FoundItemId)
                .Index(t => t.ColorId);
            
            CreateTable(
                "dbo.LostItems",
                c => new
                    {
                        LostItemId = c.Int(nullable: false, identity: true),
                        ItemName = c.String(nullable: false),
                        Description = c.String(),
                        CategoryId = c.Int(nullable: false),
                        Location = c.String(),
                        LostDate = c.DateTime(nullable: false),
                        Status = c.Int(nullable: false),
                        ImageUrl = c.String(),
                        Phone = c.String(nullable: false, maxLength: 13),
                        ReportedUserId = c.String(maxLength: 128),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        MajorColor_ColorId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.LostItemId)
                .ForeignKey("dbo.AspNetUsers", t => t.ReportedUserId)
                .ForeignKey("dbo.Categories", t => t.CategoryId, cascadeDelete: true)
                .ForeignKey("dbo.Colors", t => t.MajorColor_ColorId, cascadeDelete: true)
                .Index(t => t.CategoryId)
                .Index(t => t.ReportedUserId)
                .Index(t => t.MajorColor_ColorId);
            
            CreateTable(
                "dbo.ItemClaims",
                c => new
                    {
                        ItemClaimId = c.Int(nullable: false, identity: true),
                        FoundItemId = c.Int(nullable: false),
                        LostItemId = c.Int(nullable: false),
                        ClaimantUserId = c.String(nullable: false, maxLength: 128),
                        ProofDescription = c.String(nullable: false),
                        ProofImageUrl = c.String(),
                        Status = c.Int(nullable: false),
                        AdminRemarks = c.String(),
                        ClaimedAt = c.DateTime(nullable: false),
                        ResolvedAt = c.DateTime(),
                    })
                .PrimaryKey(t => t.ItemClaimId)
                .ForeignKey("dbo.AspNetUsers", t => t.ClaimantUserId, cascadeDelete: false)
                .ForeignKey("dbo.FoundItems", t => t.FoundItemId, cascadeDelete: false)
                .ForeignKey("dbo.LostItems", t => t.LostItemId, cascadeDelete: true)
                .Index(t => t.FoundItemId)
                .Index(t => t.LostItemId)
                .Index(t => t.ClaimantUserId);
            
        }
// Note for error 
        // সমস্যাটি কী?  আপনার ItemClaims টেবিলে তিনটি ফরেন কী(Foreign Key) আছে
        //এবং তিনটির সাথেই cascadeDelete: true দেওয়া আছে:
        //AspNetUsers $\rightarrow$ ItemClaims(cascadeDelete: true)FoundItems $\rightarrow$ ItemClaims(cascadeDelete: true)LostItems $\rightarrow$ ItemClaims(cascadeDelete: true)cascadeDelete: true মানে হলো—মূল টেবিল(যেমন LostItems বা AspNetUsers) থেকে কোনো ডাটা ডিলিট করলে ItemClaims টেবিল থেকেও তার সাথে যুক্ত ডাটা অটোমেটিক ডিলিট হয়ে যাবে।SQL Server কেন এটি আটকে দিচ্ছে?
        //ধরুন, একজন ইউজার(AspNetUsers) একটি LostItem পোস্ট করেছে এবং সেটি নিয়ে একটি ItemClaim তৈরি হয়েছে। এখন যদি ওই ইউজারকে ডিলিট করা হয়:প্রথম পথে: AspNetUsers ডিলিট হলে সরাসরি ItemClaims ডিলিট হতে চাইবে।দ্বিতীয় পথে: AspNetUsers ডিলিট হলে তার LostItems ডিলিট হবে, এবং সেই LostItems আবার ItemClaims - কে ডিলিট করতে চাইবে।একই টেবিলে(ItemClaims) একাধিক রাস্তা দিয়ে অটোমেটিক ডিলিট আসার এই দ্বন্দ্ব বা লুপ এড়াতে SQL Server নিয়ম করে দিয়েছে যে একটি টেবিলে একাধিক cascadeDelete: true রাখা যাবে না।সমাধান কী?
        //ItemClaims টেবিলের তিনটি ফরেন কী - এর মধ্যে যেকোনো একটিতে cascadeDelete: true রাখুন(যেমন শুধু LostItems-এ),
        //আর বাকি দুটিতে(AspNetUsers এবং FoundItems-এ) cascadeDelete: false করে দিন:C#.
        //ForeignKey("dbo.AspNetUsers", t => t.ClaimantUserId, cascadeDelete: false)
        //.ForeignKey("dbo.FoundItems", t => t.FoundItemId, cascadeDelete: false)
        //.ForeignKey("dbo.LostItems", t => t.LostItemId, cascadeDelete: true)
        public override void Down()
        {
            DropForeignKey("dbo.ItemClaims", "LostItemId", "dbo.LostItems");
            DropForeignKey("dbo.ItemClaims", "FoundItemId", "dbo.FoundItems");
            DropForeignKey("dbo.ItemClaims", "ClaimantUserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.FoundItems", "MajorColor_ColorId", "dbo.Colors");
            DropForeignKey("dbo.LostItems", "MajorColor_ColorId", "dbo.Colors");
            DropForeignKey("dbo.ItemColors", "LostItemId", "dbo.LostItems");
            DropForeignKey("dbo.LostItems", "CategoryId", "dbo.Categories");
            DropForeignKey("dbo.LostItems", "ReportedUserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.ItemColors", "FoundItemId", "dbo.FoundItems");
            DropForeignKey("dbo.ItemColors", "ColorId", "dbo.Colors");
            DropForeignKey("dbo.FoundItems", "CategoryId", "dbo.Categories");
            DropForeignKey("dbo.FoundItems", "ReportedUserId", "dbo.AspNetUsers");
            DropIndex("dbo.ItemClaims", new[] { "ClaimantUserId" });
            DropIndex("dbo.ItemClaims", new[] { "LostItemId" });
            DropIndex("dbo.ItemClaims", new[] { "FoundItemId" });
            DropIndex("dbo.LostItems", new[] { "MajorColor_ColorId" });
            DropIndex("dbo.LostItems", new[] { "ReportedUserId" });
            DropIndex("dbo.LostItems", new[] { "CategoryId" });
            DropIndex("dbo.ItemColors", new[] { "ColorId" });
            DropIndex("dbo.ItemColors", new[] { "FoundItemId" });
            DropIndex("dbo.ItemColors", new[] { "LostItemId" });
            DropIndex("dbo.FoundItems", new[] { "MajorColor_ColorId" });
            DropIndex("dbo.FoundItems", new[] { "ReportedUserId" });
            DropIndex("dbo.FoundItems", new[] { "CategoryId" });
            DropTable("dbo.ItemClaims");
            DropTable("dbo.LostItems");
            DropTable("dbo.ItemColors");
            DropTable("dbo.FoundItems");
            DropTable("dbo.Colors");
            DropTable("dbo.Categories");
        }
    }
}
