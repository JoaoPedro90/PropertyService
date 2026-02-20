using Microsoft.EntityFrameworkCore;
using PropertyService.Domain.Entities;

namespace PropertyService.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Propriedade> Propriedades => Set<Propriedade>();
        public DbSet<Talhao> Talhoes => Set<Talhao>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Propriedade>(e =>
            {
                e.HasKey(x => x.Id);

                e.Property(x => x.ProdutorId).IsRequired();

                e.Property(x => x.Nome)
                    .IsRequired()
                    .HasMaxLength(120);

                // Índice para evitar duplicidade por produtor
                e.HasIndex(x => new { x.ProdutorId, x.Nome }).IsUnique();

                e.HasMany(x => x.Talhoes)
                    .WithOne(x => x.Propriedade)
                    .HasForeignKey(x => x.PropriedadeId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Talhao>(e =>
            {
                e.HasKey(x => x.Id);

                e.Property(x => x.Nome)
                    .IsRequired()
                    .HasMaxLength(80);

                e.Property(x => x.Cultura)
                    .IsRequired()
                    .HasMaxLength(80);

                e.Property(x => x.AreaHa)
                    .HasColumnType("decimal(10,2)");
            });
        }
    }
}
