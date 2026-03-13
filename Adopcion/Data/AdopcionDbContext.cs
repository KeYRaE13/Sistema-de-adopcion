using Microsoft.EntityFrameworkCore;
using Adopcion.Models;

namespace Adopcion.Data
{
    public class AdopcionDbContext : DbContext
    {
        public AdopcionDbContext(DbContextOptions<AdopcionDbContext> options) : base(options) { }

        public DbSet<Mascota> Mascotas { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlite("Data Source=adopcion.db");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Mascota>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nombre).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Raza).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Especie).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Tamaño).IsRequired().HasMaxLength(20);
                entity.Property(e => e.Color).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Descripcion).HasMaxLength(500);
                entity.Property(e => e.Disponible).HasDefaultValue(true);
            });
        }
    }
}
