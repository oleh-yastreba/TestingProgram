namespace Server.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateTable3 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tests", "AllowedAttemptions", c => c.Int(nullable: false));
            DropColumn("dbo.Tests", "AllowedAtemptions");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tests", "AllowedAtemptions", c => c.Int(nullable: false));
            DropColumn("dbo.Tests", "AllowedAttemptions");
        }
    }
}
