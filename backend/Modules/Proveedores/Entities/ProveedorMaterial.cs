namespace backend.Modules;

public class ProveedorMaterial
{
    public int ProveedorMaterialId { get; set; }
    public decimal PrecioCompra { get; set; }
    public DateTimeOffset FechaCompra { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }


    public int ProveedorId { get; set; }
    public Proveedor Proveedor { get; set; }
    public int MaterialId { get; set; }
    //public Material Material { get; set; }
}