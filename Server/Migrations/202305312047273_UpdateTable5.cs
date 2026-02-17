namespace Server.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateTable5 : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.PassedTests", "Score", c => c.Double(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.PassedTests", "Score", c => c.Int(nullable: false));
        }
    }
}
