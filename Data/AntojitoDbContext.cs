using Antojito.Models;
using Microsoft.EntityFrameworkCore;

namespace Antojito.Data;

public sealed class AntojitoDbContext(DbContextOptions<AntojitoDbContext> options)
    : DbContext(options)
{
    public DbSet<Producto> Productos => Set<Producto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var productos = modelBuilder.Entity<Producto>();
        productos.ToTable("Productos");
        productos.HasKey(producto => producto.Id);
        productos.Property(producto => producto.Nombre).HasMaxLength(120).IsRequired();
        productos.Property(producto => producto.Categoria).HasMaxLength(60).IsRequired();
        productos.Property(producto => producto.Descripcion).HasMaxLength(255);
        productos.Property(producto => producto.Precio).HasPrecision(10, 2);
        productos.Property(producto => producto.Disponible).IsRequired();

        productos.HasData(
            new Producto { Id = 1, Nombre = "Arepa de choclo", Categoria = "Entradas", Descripcion = "Arepa dulce de maíz con queso", Precio = 8500, Disponible = true },
            new Producto { Id = 2, Nombre = "Antojito burger", Categoria = "Hamburguesas", Descripcion = "Hamburguesa de la casa con papas", Precio = 19900, Disponible = true },
            new Producto { Id = 3, Nombre = "Papas criollas", Categoria = "Acompañamientos", Descripcion = "Papas criollas doradas", Precio = 7000, Disponible = true },
            new Producto { Id = 4, Nombre = "Jugo de lulo", Categoria = "Bebidas", Descripcion = "Jugo natural de lulo", Precio = 6000, Disponible = true });
    }
}
