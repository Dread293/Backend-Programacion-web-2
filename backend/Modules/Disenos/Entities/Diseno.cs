namespace backend.Modules;

public class Diseno
{
    public int IdDiseno { get; set; }
    public int? Version { get; set; }
    public string? Estado { get; set; }
    public DateTime? FechaInicio { get; set; }
    public DateTime? FechaAprobacion { get; set; }
    public string? Observaciones { get; set; }
    public int? IdPedido { get; set; }
    public int? IdUsuarioDisenador { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // N a 1 (opcional): muchos diseños -> un pedido
    public Pedido? Pedido { get; set; }
    // N a 1 (opcional): muchos diseños -> un diseñador
    public Disenador? Disenador { get; set; }

    // 1 a N: un diseño -> muchos archivos adjuntos
    public ICollection<ArchivoAdjunto> Archivos { get; set; } = new List<ArchivoAdjunto>();
}