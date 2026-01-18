using Microsoft.EntityFrameworkCore;
using BuyukEsnaf.Models;

namespace BuyukEsnaf.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Musteri> Musteriler { get; set; }
        public DbSet<Fatura> Faturalar { get; set; }
        public DbSet<FaturaKalemi> FaturaKalemleri { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Musteri configuration
            modelBuilder.Entity<Musteri>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Ad).IsRequired().HasMaxLength(200);
            });

            // Fatura configuration
            modelBuilder.Entity<Fatura>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FaturaNo).IsRequired().HasMaxLength(50);
                entity.Property(e => e.ToplamTutar).HasPrecision(18, 2);
                entity.Property(e => e.KdvToplam).HasPrecision(18, 2);
                entity.Property(e => e.GenelToplam).HasPrecision(18, 2);
                
                entity.HasOne(e => e.Musteri)
                    .WithMany(m => m.Faturalar)
                    .HasForeignKey(e => e.MusteriId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // FaturaKalemi configuration
            modelBuilder.Entity<FaturaKalemi>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Aciklama).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Miktar).HasPrecision(18, 2);
                entity.Property(e => e.BirimFiyat).HasPrecision(18, 2);
                entity.Property(e => e.KdvOrani).HasPrecision(5, 2);
                entity.Property(e => e.AraToplam).HasPrecision(18, 2);
                entity.Property(e => e.KdvTutari).HasPrecision(18, 2);
                entity.Property(e => e.Toplam).HasPrecision(18, 2);
                
                entity.HasOne(e => e.Fatura)
                    .WithMany(f => f.FaturaKalemleri)
                    .HasForeignKey(e => e.FaturaId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
