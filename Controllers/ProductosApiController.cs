using Antojito.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Antojito.Controllers;

[ApiController]
[Route("api/productos")]
public sealed class ProductosApiController(AntojitoDbContext db) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ProductoRespuesta>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ProductoRespuesta>>> Listar(
        [FromQuery] string? categoria,
        CancellationToken cancellationToken)
    {
        var consulta = db.Productos
            .AsNoTracking()
            .Where(producto => producto.Disponible);

        if (!string.IsNullOrWhiteSpace(categoria))
        {
            var categoriaNormalizada = categoria.Trim();
            consulta = consulta.Where(producto => producto.Categoria == categoriaNormalizada);
        }

        var productos = await consulta
            .OrderBy(producto => producto.Categoria)
            .ThenBy(producto => producto.Nombre)
            .Select(producto => new ProductoRespuesta(
                producto.Id,
                producto.Nombre,
                producto.Categoria,
                producto.Descripcion,
                producto.Precio,
                producto.Disponible,
                producto.PrecioAntes,
                producto.Descuento,
                producto.Combo,
                producto.Adiciones.OrderBy(adicion => adicion.Orden)
                    .Select(adicion => new AdicionRespuesta(adicion.Nombre, adicion.Precio)).ToList()))
            .ToListAsync(cancellationToken);

        return Ok(productos);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProductoRespuesta), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductoRespuesta>> Obtener(
        int id,
        CancellationToken cancellationToken)
    {
        var producto = await db.Productos
            .AsNoTracking()
            .Where(producto => producto.Id == id && producto.Disponible)
            .Select(producto => new ProductoRespuesta(
                producto.Id,
                producto.Nombre,
                producto.Categoria,
                producto.Descripcion,
                producto.Precio,
                producto.Disponible,
                producto.PrecioAntes,
                producto.Descuento,
                producto.Combo,
                producto.Adiciones.OrderBy(adicion => adicion.Orden)
                    .Select(adicion => new AdicionRespuesta(adicion.Nombre, adicion.Precio)).ToList()))
            .SingleOrDefaultAsync(cancellationToken);

        return producto is null ? NotFound() : Ok(producto);
    }
}

public sealed record ProductoRespuesta(
    int Id,
    string Nombre,
    string Categoria,
    string? Descripcion,
    decimal Precio,
    bool Disponible,
    decimal? PrecioAntes,
    int Descuento,
    string? Combo,
    IReadOnlyList<AdicionRespuesta> Adiciones);

public sealed record AdicionRespuesta(string Nombre, decimal Precio);
