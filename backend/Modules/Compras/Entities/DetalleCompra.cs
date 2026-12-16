namespace backend.Modules;

public class DetalleCompra
{
    public int DetalleCompraId { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }


    public int CompraId { get; set; }
    public Compra Compra { get; set; } = null!;
    public int MaterialId { get; set; }
    public Material Material { get; set; } = null!;

    public DetalleCompra(int cantidad, decimal precioUnitario, decimal subtotal, int materialId)
    {
        Cantidad = cantidad;
        PrecioUnitario = precioUnitario;
        Subtotal = subtotal;
        MaterialId = materialId;

        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = null;
    }
}
