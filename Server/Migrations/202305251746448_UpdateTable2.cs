namespace Server.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateTable2 : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Questions", "Title", c => c.String(nullable: false, maxLength: 1000));
            DropColumn("dbo.Questions", "Description");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Questions", "Description", c => c.String(nullable: false, maxLength: 1000));
            AlterColumn("dbo.Questions", "Title", c => c.String(nullable: false, maxLength: 300));
        }
    }
}
