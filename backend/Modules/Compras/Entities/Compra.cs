namespace backend.Modules;

public class Compra
{
    public int CompraId { get; set; }
    public string Numero { get; set; } = null!;
    public DateTimeOffset FechaCompra { get; set; }
    public string Estado { get; set; } = null!;
    public decimal Total { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }


    public int ProveedorId { get; set; }
    public Proveedor Proveedor { get; set; } = null!;
    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;

    public ICollection<DetalleCompra> DetallesCompras { get; set; } = new List<DetalleCompra>();


    public Compra()
    {
        
    }
    public Compra(string numero, decimal total, int proveedorId, int usuarioId, ICollection<DetalleCompra> detalles)
    {
        Numero = numero;
        Total = total;
        ProveedorId = proveedorId;
        UsuarioId = usuarioId;
        DetallesCompras = detalles;

        var ahora = DateTimeOffset.UtcNow;
        FechaCompra = ahora;
        Estado = "En proceso";
        CreatedAt = ahora;
        UpdatedAt = null;
        DeletedAt = null;
    }
}
