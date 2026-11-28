using Antojito.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Antojito.Controllers;

[Route("catalogo")]
public sealed class CatalogoController(AntojitoDbContext db) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var productos = await db.Productos
            .AsNoTracking()
            .Where(producto => producto.Disponible)
            .OrderBy(producto => producto.Categoria)
            .ThenBy(producto => producto.Nombre)
            .ToListAsync(cancellationToken);

        return View("Listar", productos);
    }
}
