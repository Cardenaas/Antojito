using Antojito.Models;
using Microsoft.EntityFrameworkCore;

namespace Antojito.Data;

public sealed class AntojitoDbContext(DbContextOptions<AntojitoDbContext> options)
    : DbContext(options)
{
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<AdicionProducto> AdicionesProducto => Set<AdicionProducto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var productos = modelBuilder.Entity<Producto>();
        productos.ToTable("Productos");
        productos.HasKey(producto => producto.Id);
        productos.Property(producto => producto.Nombre).HasMaxLength(120).IsRequired();
        productos.Property(producto => producto.Categoria).HasMaxLength(60).IsRequired();
        productos.Property(producto => producto.Descripcion).HasMaxLength(255);
        productos.Property(producto => producto.Precio).HasPrecision(10, 2);
        productos.Property(producto => producto.PrecioAntes).HasPrecision(10, 2);
        productos.Property(producto => producto.Combo).HasMaxLength(180);
        productos.Property(producto => producto.Descuento).IsRequired();
        productos.Property(producto => producto.Disponible).IsRequired();

        var adiciones = modelBuilder.Entity<AdicionProducto>();
        adiciones.ToTable("AdicionesProducto");
        adiciones.HasKey(adicion => adicion.Id);
        adiciones.Property(adicion => adicion.Nombre).HasMaxLength(100).IsRequired();
        adiciones.Property(adicion => adicion.Precio).HasPrecision(10, 2);
        adiciones.HasOne(adicion => adicion.Producto)
            .WithMany(producto => producto.Adiciones)
            .HasForeignKey(adicion => adicion.ProductoId)
            .OnDelete(DeleteBehavior.Cascade);
        adiciones.HasIndex(adicion => new { adicion.ProductoId, adicion.Orden });

        productos.HasData(
            new Producto { Id = 1, Nombre = "Arepa de choclo", Categoria = "Entradas", Descripcion = "Arepa dulce de maíz con queso", Precio = 8500, Combo = "Agrégale jugo por $4.500", Disponible = true, Descuento = 0 },
            new Producto { Id = 2, Nombre = "Antojito burger", Categoria = "Hamburguesas", Descripcion = "Hamburguesa de la casa con papas", Precio = 19900, Descuento = 10, Combo = "Papas y gaseosa por $7.000", Disponible = true },
            new Producto { Id = 3, Nombre = "Papas criollas", Categoria = "Acompañamientos", Descripcion = "Papas criollas doradas", Precio = 7000, Disponible = true, Descuento = 0 },
            new Producto { Id = 4, Nombre = "Jugo de lulo", Categoria = "Bebidas", Descripcion = "Jugo natural de lulo", Precio = 6000, Disponible = false, Descuento = 0 });

        adiciones.HasData(
            new AdicionProducto { Id = 1, ProductoId = 1, Nombre = "Queso extra", Precio = 2500, Orden = 1 },
            new AdicionProducto { Id = 2, ProductoId = 1, Nombre = "Chorizo", Precio = 4000, Orden = 2 },
            new AdicionProducto { Id = 3, ProductoId = 1, Nombre = "Suero costeño", Precio = 1500, Orden = 3 },
            new AdicionProducto { Id = 4, ProductoId = 2, Nombre = "Tocineta extra", Precio = 3000, Orden = 1 },
            new AdicionProducto { Id = 5, ProductoId = 2, Nombre = "Queso cheddar", Precio = 2000, Orden = 2 },
            new AdicionProducto { Id = 6, ProductoId = 2, Nombre = "Champiñones", Precio = 2500, Orden = 3 },
            new AdicionProducto { Id = 7, ProductoId = 3, Nombre = "Suero extra", Precio = 1500, Orden = 1 },
            new AdicionProducto { Id = 8, ProductoId = 3, Nombre = "Queso costeño", Precio = 2000, Orden = 2 },
            new AdicionProducto { Id = 9, ProductoId = 3, Nombre = "Tocineta", Precio = 3000, Orden = 3 },
            new AdicionProducto { Id = 10, ProductoId = 4, Nombre = "Con leche", Precio = 1000, Orden = 1 },
            new AdicionProducto { Id = 11, ProductoId = 4, Nombre = "Poco hielo", Precio = 0, Orden = 2 },
            new AdicionProducto { Id = 12, ProductoId = 4, Nombre = "Sin azúcar", Precio = 0, Orden = 3 });
    }
}
