using API.Models;
using Microsoft.EntityFrameworkCore;

namespace API;

class APIContext : DbContext
{
  public DbSet<Dato> Datos { get; set; }

  public APIContext(DbContextOptions<APIContext> options) : base(options) { }

  protected override void OnModelCreating(ModelBuilder modelBuilder) {

    modelBuilder.Entity<Dato>(dato => {
      dato.HasKey(e => e.DatoId);
      dato.Property(e => e.DatoId).ValueGeneratedOnAdd();
      dato.Property(e => e.Pais).IsRequired();
      dato.Property(e => e.Canal).IsRequired();
      dato.Property(e => e.Promocion).IsRequired();
      dato.Property(e => e.Cliente).IsRequired();
      dato.Property(e => e.Familia).IsRequired()
                          .HasConversion(
                            v => string.Join(',', v),
                            v => v.Split(',', StringSplitOptions.RemoveEmptyEntries));
      dato.Property(e => e.Periodo).IsRequired();
      dato.Property(e => e.Plazos).IsRequired()
                          .HasConversion(
                            v => string.Join(',', v),
                            v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray());
      dato.Property(e => e.Productos).IsRequired()
                          .HasConversion(
                            v => string.Join(',', v),
                            v => v.Split(',', StringSplitOptions.RemoveEmptyEntries));
      dato.Property(e => e.Sucursales).IsRequired()
                          .HasConversion(
                            v => string.Join(',', v),
                            v => v.Split(',', StringSplitOptions.RemoveEmptyEntries));
    });
  }
}