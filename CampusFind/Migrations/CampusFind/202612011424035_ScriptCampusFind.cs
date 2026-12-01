namespace CampusFind.Migrations.CampusFind
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ScriptCampusFind : DbMigration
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
                        MajorColorId = c.Int(nullable: false),
                        Status = c.Int(nullable: false),
                        ImageUrl = c.String(),
                        Phone = c.String(nullable: false, maxLength: 13),
                        ReportedUserId = c.String(),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                    })
                .PrimaryKey(t => t.FoundItemId)
                .ForeignKey("dbo.Categories", t => t.CategoryId, cascadeDelete: true)
                .ForeignKey("dbo.Colors", t => t.MajorColorId, cascadeDelete: true)
                .Index(t => t.CategoryId)
                .Index(t => t.MajorColorId);
            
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
                        ReportedUserId = c.String(),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                    })
                .PrimaryKey(t => t.LostItemId)
                .ForeignKey("dbo.Categories", t => t.CategoryId, cascadeDelete: true)
                .ForeignKey("dbo.Colors", t => t.MajorColorId, cascadeDelete: true)
                .Index(t => t.CategoryId)
                .Index(t => t.MajorColorId);
            
            CreateTable(
                "dbo.ItemClaims",
                c => new
                    {
                        ItemClaimId = c.Int(nullable: false, identity: true),
                        FoundItemId = c.Int(nullable: false),
                        LostItemId = c.Int(nullable: false),
                        ClaimantUserId = c.String(),
                        ProofDescription = c.String(nullable: false),
                        ProofImageUrl = c.String(),
                        Status = c.Int(nullable: false),
                        AdminRemarks = c.String(),
                        ClaimedAt = c.DateTime(nullable: false),
                        ResolvedAt = c.DateTime(),
                    })
                .PrimaryKey(t => t.ItemClaimId)
                .ForeignKey("dbo.FoundItems", t => t.FoundItemId)
                .ForeignKey("dbo.LostItems", t => t.LostItemId)
                .Index(t => t.FoundItemId)
                .Index(t => t.LostItemId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ItemClaims", "LostItemId", "dbo.LostItems");
            DropForeignKey("dbo.ItemClaims", "FoundItemId", "dbo.FoundItems");
            DropForeignKey("dbo.ItemColors", "LostItemId", "dbo.LostItems");
            DropForeignKey("dbo.LostItems", "MajorColorId", "dbo.Colors");
            DropForeignKey("dbo.LostItems", "CategoryId", "dbo.Categories");
            DropForeignKey("dbo.ItemColors", "FoundItemId", "dbo.FoundItems");
            DropForeignKey("dbo.ItemColors", "ColorId", "dbo.Colors");
            DropForeignKey("dbo.FoundItems", "MajorColorId", "dbo.Colors");
            DropForeignKey("dbo.FoundItems", "CategoryId", "dbo.Categories");
            DropIndex("dbo.ItemClaims", new[] { "LostItemId" });
            DropIndex("dbo.ItemClaims", new[] { "FoundItemId" });
            DropIndex("dbo.LostItems", new[] { "MajorColorId" });
            DropIndex("dbo.LostItems", new[] { "CategoryId" });
            DropIndex("dbo.ItemColors", new[] { "ColorId" });
            DropIndex("dbo.ItemColors", new[] { "FoundItemId" });
            DropIndex("dbo.ItemColors", new[] { "LostItemId" });
            DropIndex("dbo.FoundItems", new[] { "MajorColorId" });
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
