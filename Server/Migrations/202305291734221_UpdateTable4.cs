namespace Server.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateTable4 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.PassedTests", "Score", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.PassedTests", "Score");
        }
    }
}
