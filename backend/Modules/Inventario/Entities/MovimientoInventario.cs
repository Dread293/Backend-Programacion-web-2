namespace backend.Modules;

public class MovimientoInventario
{
    public int IdMovimiento { get; set; }
    public string? Tipo { get; set; }
    public decimal? Cantidad { get; set; }
    public DateTime? Fecha { get; set; }
    public string? Motivo { get; set; }
    public int? IdTarea { get; set; }
    public int? IdMaterial { get; set; }
    public int? IdUsuarioTaller { get; set; }
    public int? IdAlmacen { get; set; }

    // N a 1 (opcional): muchos movimientos -> una orden de trabajo
    public OrdenTrabajo? OrdenTrabajo { get; set; }
    // N a 1 (opcional): muchos movimientos -> un material
    public Material? Material { get; set; }
    // N a 1 (opcional): muchos movimientos -> un trabajador de taller
    public PersonalTaller? PersonalTaller { get; set; }
    public Almacen? Almacen { get; set; }
}
