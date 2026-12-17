namespace backend.Modules;

public class Almacen
{
    public int IdAlmacen { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Ubicacion { get; set; }
    public string? Responsable { get; set; }
    public bool Estado { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    // 1 a N: un almacén -> muchas filas de stock
    public ICollection<StockAlmacen> Stocks { get; set; } = new List<StockAlmacen>();
}