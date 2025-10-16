using System.Data.Entity;
namespace Asp.NetFrameworkNoteBook.Models
{
    public class UyeContext : DbContext
    {
        public UyeContext() : base("name=UyeBilgiContext") { }
        public virtual DbSet<Uye> Uyeler { get; set; }

        public System.Data.Entity.DbSet<Asp.NetFrameworkNoteBook.Models.Noot> Noots { get; set; }
    }
}