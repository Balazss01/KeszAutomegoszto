using Automegoszto.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Automegoszto.Data
{
    public class AutomegosztoContext : DbContext
    {
        public DbSet<Models.Auto> Autok { get; set; } = null!;
        public DbSet<Models.Berles> Berlesek { get; set; } = null!;
        public AutomegosztoContext(DbContextOptions<AutomegosztoContext> options) : base(options)
        {
        }
        public DbSet<Feladat3ViewModel> Feladat3ViewModel { get; set; }  // DbSet hozzáadása

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Kulcs nélküli entitás definiálása
            modelBuilder.Entity<Feladat3ViewModel>(entity =>
            {
                entity.HasNoKey();
                entity.ToView(null);  // Nem kapcsolódik adatbázis táblához
                entity.Property(e => e.Rendszam).HasColumnName("rendszam");
            });
        }

    }
}
