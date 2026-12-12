namespace backend.Modules;

public class Material
{
    public int MaterialId { get; set; }

    public string Nombre { get; set; } = null!;
    public string? Descripcion { get; set; }
    public string? Unidad { get; set; }

    public decimal StockActual { get; set; }
    public decimal StockMinimo { get; set; }

    public int CategoriaMaterialId { get; set; }

    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }

    // Relación: muchos materiales pertenecen a una categoría
    public CategoriaMaterial CategoriaMaterial { get; set; } = null!;

    // Un material puede tener muchos movimientos
    public ICollection<MovimientoInventario> MovimientosInventario { get; set; } = new List<MovimientoInventario>();

    // Un material puede estar en varios almacenes
    public ICollection<StockAlmacen> StocksAlmacen { get; set; } = new List<StockAlmacen>();
}