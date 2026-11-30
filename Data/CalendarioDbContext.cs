using CalendarioCande.Models;
using Microsoft.EntityFrameworkCore;

namespace CalendarioCande.Data;

public class CalendarioDbContext : DbContext
{
    public CalendarioDbContext(DbContextOptions<CalendarioDbContext> options) : base(options)
    {
    }

    public DbSet<DiaContenido> DiasContenido => Set<DiaContenido>();
    public DbSet<DiaEstado> DiasEstado => Set<DiaEstado>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<DiaContenido>()
            .HasKey(d => d.NumeroDia);

        modelBuilder.Entity<DiaEstado>()
            .HasKey(d => d.NumeroDia);
    }
}
