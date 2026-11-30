namespace CampusFind.Migrations.CampusFind
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ScriptCampusFind1 : DbMigration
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
            
            //CreateTable(
            //    "dbo.AspNetUsers",
            //    c => new
            //        {
            //            Id = c.String(nullable: false, maxLength: 128),
            //            Email = c.String(),
            //            EmailConfirmed = c.Boolean(nullable: false),
            //            PasswordHash = c.String(),
            //            SecurityStamp = c.String(),
            //            PhoneNumber = c.String(),
            //            PhoneNumberConfirmed = c.Boolean(nullable: false),
            //            TwoFactorEnabled = c.Boolean(nullable: false),
            //            LockoutEndDateUtc = c.DateTime(),
            //            LockoutEnabled = c.Boolean(nullable: false),
            //            AccessFailedCount = c.Int(nullable: false),
            //            UserName = c.String(),
            //        })
            //    .PrimaryKey(t => t.Id);
            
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
                        MajorColorId = c.Int(nullable: false),
                        Status = c.Int(nullable: false),
                        ImageUrl = c.String(),
                        Phone = c.String(nullable: false, maxLength: 13),
                        ReportedUserId = c.String(maxLength: 128),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                    })
                .PrimaryKey(t => t.LostItemId)
                .ForeignKey("dbo.AspNetUsers", t => t.ReportedUserId)
                .ForeignKey("dbo.Categories", t => t.CategoryId, cascadeDelete: true)
                .ForeignKey("dbo.Colors", t => t.MajorColorId, cascadeDelete: true)
                .Index(t => t.CategoryId)
                .Index(t => t.MajorColorId)
                .Index(t => t.ReportedUserId);
            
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
        
        public override void Down()
        {
            DropForeignKey("dbo.ItemClaims", "LostItemId", "dbo.LostItems");
            DropForeignKey("dbo.ItemClaims", "FoundItemId", "dbo.FoundItems");
            DropForeignKey("dbo.ItemClaims", "ClaimantUserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.FoundItems", "MajorColor_ColorId", "dbo.Colors");
            DropForeignKey("dbo.ItemColors", "LostItemId", "dbo.LostItems");
            DropForeignKey("dbo.LostItems", "MajorColorId", "dbo.Colors");
            DropForeignKey("dbo.LostItems", "CategoryId", "dbo.Categories");
            DropForeignKey("dbo.LostItems", "ReportedUserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.ItemColors", "FoundItemId", "dbo.FoundItems");
            DropForeignKey("dbo.ItemColors", "ColorId", "dbo.Colors");
            DropForeignKey("dbo.FoundItems", "CategoryId", "dbo.Categories");
            DropForeignKey("dbo.FoundItems", "ReportedUserId", "dbo.AspNetUsers");
            DropIndex("dbo.ItemClaims", new[] { "ClaimantUserId" });
            DropIndex("dbo.ItemClaims", new[] { "LostItemId" });
            DropIndex("dbo.ItemClaims", new[] { "FoundItemId" });
            DropIndex("dbo.LostItems", new[] { "ReportedUserId" });
            DropIndex("dbo.LostItems", new[] { "MajorColorId" });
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
            //DropTable("dbo.AspNetUsers");
            DropTable("dbo.FoundItems");
            DropTable("dbo.Colors");
            DropTable("dbo.Categories");
        }
    }
}
