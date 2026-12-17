namespace backend.Modules;

public class Material
{
    public int IdMaterial { get; set; }
    public string? Nombre { get; set; }
    public string? Descripcion { get; set; }
    public string? Unidad { get; set; }
    public decimal? StockActual { get; set; }
    public decimal? StockMinimo { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
    public int IdCategoria { get; set; }

    // N a 1 (obligatoria): muchos materiales -> una categoría
    public CategoriaMaterial Categoria { get; set; } = null!;

    // 1 a N: un material -> muchos movimientos de inventario
    public ICollection<MovimientoInventario> Movimientos { get; set; } = new List<MovimientoInventario>();
    // 1 a N: un material -> muchas filas de stock (una por almacén)
    public ICollection<StockAlmacen> Stocks { get; set; } = new List<StockAlmacen>();
    // 1 a N: un material -> muchos proveedores (Persona 5; descomentar cuando exista ProveedorMaterial)
    public ICollection<ProveedorMaterial> Proveedores { get; set; } = new List<ProveedorMaterial>();
    // 1 a N: un material -> muchos detalles de compra (Persona 5; descomentar cuando exista DetalleCompra)
    public ICollection<DetalleCompra> DetallesCompra { get; set; } = new List<DetalleCompra>();
}