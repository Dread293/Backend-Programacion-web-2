namespace backend.Modules;

public class OrdenTrabajo
{
    public int IdTarea { get; set; }
    public string? TipoTarea { get; set; }
    public string? Estado { get; set; }
    public DateTime? FechaAsignacion { get; set; }
    public DateTime? FechaFin { get; set; }
    public decimal? AvancePct { get; set; }
    public int? IdPedido { get; set; }
    public int? IdUsuarioAsigna { get; set; }
    public int? IdUsuarioEjecuta { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // N a 1 (opcional): muchas órdenes -> un pedido
    public Pedido? Pedido { get; set; }
    // N a 1 (opcional): muchas órdenes -> un administrador (quien asigna)
    public Administrador? Asignador { get; set; }
    // N a 1 (opcional): muchas órdenes -> un trabajador de taller (quien ejecuta)
    public PersonalTaller? Ejecutor { get; set; }

    // 1 a N: una orden -> muchos movimientos de inventario
    public ICollection<MovimientoInventario> Movimientos { get; set; } = new List<MovimientoInventario>();
}