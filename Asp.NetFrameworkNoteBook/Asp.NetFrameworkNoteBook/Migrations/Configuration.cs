namespace Asp.NetFrameworkNoteBook.Migrations
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<Asp.NetFrameworkNoteBook.Models.UyeContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
            ContextKey = "Asp.NetFrameworkNoteBook.Models.UyeContext";
        }

        protected override void Seed(Asp.NetFrameworkNoteBook.Models.UyeContext context)
        {
            //  This method will be called after migrating to the latest version.

            //  You can use the DbSet<T>.AddOrUpdate() helper extension method
            //  to avoid creating duplicate seed data.
        }
    }
}
