namespace Antojito.Models;

public sealed class AdicionProducto
{
    public int Id { get; set; }
    public int ProductoId { get; set; }
    public string Nombre { get; set; } = "";
    public decimal Precio { get; set; }
    public int Orden { get; set; }
    public Producto Producto { get; set; } = null!;
}
