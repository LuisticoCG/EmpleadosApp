using Empleados.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Empleados.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Empleado> Empleados => Set<Empleado>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Empleado>(e =>
        {
            e.ToTable("Empleados");
            e.HasKey(x => x.Id);
            e.Property(x => x.Nombre).HasMaxLength(100).IsRequired();
            e.Property(x => x.Telefono).HasMaxLength(20).IsRequired();
            e.Property(x => x.Puesto).HasMaxLength(100).IsRequired();
            e.Property(x => x.FechaIngreso).HasColumnType("date");
        });
    }
}