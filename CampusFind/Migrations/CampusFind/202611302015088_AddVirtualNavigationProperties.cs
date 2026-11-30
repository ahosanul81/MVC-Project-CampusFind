namespace CampusFind.Migrations.CampusFind
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddVirtualNavigationProperties : DbMigration
    {
        public override void Up()
        {
            RenameColumn(table: "dbo.FoundItems", name: "MajorColor_ColorId", newName: "MajorColorId");
            RenameIndex(table: "dbo.FoundItems", name: "IX_MajorColor_ColorId", newName: "IX_MajorColorId");
        }
        
        public override void Down()
        {
            RenameIndex(table: "dbo.FoundItems", name: "IX_MajorColorId", newName: "IX_MajorColor_ColorId");
            RenameColumn(table: "dbo.FoundItems", name: "MajorColorId", newName: "MajorColor_ColorId");
        }
    }
}
