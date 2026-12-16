
namespace backend.Modules;

public class Compra
{
    public int CompraId { get; set; }
    public string Numero { get; set; }
    public DateTimeOffset FechaCompra { get; set; }
    public string Estado { get; set; }//()
    public decimal Total { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }


    public int ProveedorId { get; set; }
    public Proveedor Proveedor { get; set; }
    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; }

    public ICollection<DetalleCompra> DetallesCompras { get; set; }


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

        FechaCompra = DateTime.UtcNow;
        Estado = "En proceso"; //Posible cambio con enums
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = null;
        DeletedAt = null;
    }
}

