using Microsoft.EntityFrameworkCore;
using SporSalonu.Models;

namespace SporSalonu.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Kullanici> Kullanicilar { get; set; }
    public DbSet<Paket> Paketler { get; set; }
    public DbSet<Uye> Uyeler { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Uye>()
            .HasOne(u => u.Paket)
            .WithMany()
            .HasForeignKey(u => u.PaketId);

        modelBuilder.Entity<Uye>()
            .HasOne(u => u.Kullanici)
            .WithMany()
            .HasForeignKey(u => u.KullaniciId);
    }
}
