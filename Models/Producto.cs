namespace Antojito.Models;

public sealed class Producto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Categoria { get; set; } = "";
    public string? Descripcion { get; set; }
    public decimal Precio { get; set; }
    public decimal? PrecioAntes { get; set; }
    public int Descuento { get; set; }
    public string? Combo { get; set; }
    public bool Disponible { get; set; }
    public List<AdicionProducto> Adiciones { get; set; } = [];
}
