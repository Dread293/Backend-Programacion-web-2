namespace backend.Modules;

public class Almacen
{
    public int AlmacenId { get; set; }

    public string Nombre { get; set; } = null!;
    public string? Ubicacion { get; set; }
    public string? Responsable { get; set; }

    public short Estado { get; set; }

    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }

    // Un almacén puede tener varios registros de stock
    public ICollection<StockAlmacen> StocksAlmacen { get; set; } = new List<StockAlmacen>();
}