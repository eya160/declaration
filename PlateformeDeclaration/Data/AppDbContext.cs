using Microsoft.EntityFrameworkCore;
using PlateformeDeclaration.Models;

namespace PlateformeDeclaration.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<DeclarationCadeaux> Declarations { get; set; }
        public DbSet<DemandeConseil> Demandes { get; set; }
        public DbSet<Signalement> Signalements { get; set; }
    }
}
