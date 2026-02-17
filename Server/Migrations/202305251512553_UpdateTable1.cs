namespace Server.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateTable1 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tests", "IsActive", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tests", "IsActive");
        }
    }
}
