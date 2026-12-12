// Ruta: Modules/Pedidos/models/HistorialEstadoPedido.cs
using backend.Modules;


namespace backend.Modules;

public class HistorialEstadoPedido
{
    public int IdHistorial { get; set; }
    public int IdPedido { get; set; }
    public int IdUsuario { get; set; }
    public string? EstadoAnterior { get; set; }
    public string EstadoNuevo { get; set; } = string.Empty;
    public DateTime FechaCambio { get; set; }
    public string? Observacion { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Pedido Pedidos { get; set; }
    public Usuario Usuarios { get; set; }
}