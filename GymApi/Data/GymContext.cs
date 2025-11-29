using Microsoft.EntityFrameworkCore;
using GymApi.Models;
namespace GymApi.Data
{
public class GymContext : DbContext
{
    public GymContext(DbContextOptions<GymContext> options) : base(options) { }

    public DbSet<Socio> Socios { get; set; }
    public DbSet<Membresia> Membresias { get; set; }
    public DbSet<Pago> Pagos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Socio>().HasIndex(s => s.Dni).IsUnique();

        modelBuilder.Entity<Membresia>()
            .HasOne(m => m.Socio)
            .WithMany()
            .HasPrincipalKey(s => s.Dni)
            .HasForeignKey(m => m.SocioId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Pago>()
            .HasOne(p => p.Socio)
            .WithMany()
            .HasPrincipalKey(s => s.Dni)
            .HasForeignKey(p => p.SocioId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

}