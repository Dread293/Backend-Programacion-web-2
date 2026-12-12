// Ruta: Modules/Pedidos/models/HistorialEstadoPedido.cs
using Backend.Infrastructure.Referencias;

namespace Backend.Modules.Pedidos.Models;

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
    public Pedido Pedido { get; set; }
    public UsuarioReferencia UsuarioReferencia { get; set; }
}
