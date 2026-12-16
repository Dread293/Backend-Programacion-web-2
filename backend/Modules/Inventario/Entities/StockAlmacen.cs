namespace backend.Modules;

public class StockAlmacen
{
    public int IdStock { get; set; }
    public int IdAlmacen { get; set; }
    public int IdMaterial { get; set; }
    public decimal Cantidad { get; set; }
    public decimal StockMinimo { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // N a 1 (obligatoria): muchas filas de stock -> un almacén
    public Almacen Almacen { get; set; } = null!;
    // N a 1 (obligatoria): muchas filas de stock -> un material
    public Material Material { get; set; } = null!;
}