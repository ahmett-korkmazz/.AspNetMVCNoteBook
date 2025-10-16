namespace Asp.NetFrameworkNoteBook.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate1 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Noots",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        UserNameID = c.Int(nullable: false),
                        NootStr = c.String(),
                        Date = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.ID);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Noots");
        }
    }
}
