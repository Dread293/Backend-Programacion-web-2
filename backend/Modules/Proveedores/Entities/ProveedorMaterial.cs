namespace backend.Modules;

public class ProveedorMaterial
{
    public int ProveedorMaterialId { get; set; }
    public decimal PrecioCompra { get; set; }
    public DateTimeOffset FechaCompra { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }


    public int ProveedorId { get; set; }
    public Proveedor Proveedor { get; set; } = null!;
    public int MaterialId { get; set; }
    public Material Material { get; set; } = null!;

    public ProveedorMaterial(int proveedorId, int materialId, decimal precioCompra)
    {
        ProveedorId = proveedorId;
        MaterialId = materialId;
        PrecioCompra = precioCompra;

        var ahora = DateTimeOffset.UtcNow;
        FechaCompra = ahora;
        CreatedAt = ahora;
        UpdatedAt = ahora;
    }//modificar cuando se confirme como manejarlo
}
