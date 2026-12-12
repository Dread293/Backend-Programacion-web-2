namespace backend.Modules;

public class StockAlmacen
{
    public int StockAlmacenId { get; set; }

    public int AlmacenId { get; set; }
    public int MaterialId { get; set; }

    public decimal Cantidad { get; set; }
    public decimal StockMinimo { get; set; }

    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }

    // Relaciones
    public Almacen Almacen { get; set; } = null!;
    public Material Material { get; set; } = null!;
}