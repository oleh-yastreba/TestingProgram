namespace Server.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateTable6 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.PassedTests", "MaxScore", c => c.Double(nullable: false));
            AddColumn("dbo.PassedTests", "PassedScore", c => c.Double(nullable: false));
            DropColumn("dbo.PassedTests", "Score");
        }
        
        public override void Down()
        {
            AddColumn("dbo.PassedTests", "Score", c => c.Double(nullable: false));
            DropColumn("dbo.PassedTests", "PassedScore");
            DropColumn("dbo.PassedTests", "MaxScore");
        }
    }
}
