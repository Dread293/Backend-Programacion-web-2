namespace backend.Modules;

public class ArchivoAdjunto
{
    public int IdArchivo { get; set; }
    public string? Nombre { get; set; }
    public string? Tipo { get; set; }
    public string? RutaArchivo { get; set; }
    public int? Version { get; set; }
    public DateTime? FechaCarga { get; set; }
    public int? IdPedido { get; set; }
    public int? IdDiseno { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // N a 1 (opcional): muchos archivos -> un pedido
    public Pedido? Pedido { get; set; }
    // N a 1 (opcional): muchos archivos -> un diseño
    public Diseno? Diseno { get; set; }
}