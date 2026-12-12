// Ruta: Modules/Pedidos/models/Pedido.cs
using Backend.Infrastructure.Referencias;

namespace Backend.Modules.Pedidos.Models;

public class Pedido
{
    public int IdPedido { get; set; }
    public string? Codigo { get; set; }
    public DateTime? FechaPedido { get; set; }
    public DateTime? FechaEntrega { get; set; }
    public string? Estado { get; set; }
    public string? Prioridad { get; set; }
    public decimal? Total { get; set; }
    public decimal? Saldo { get; set; }
    public int? DiasRestantes { get; set; }
    public int? IdCliente { get; set; }
    public int? IdSecretaria { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Cliente? Cliente { get; set; }
    public SecretariaReferencia? SecretariaReferencia { get; set; }
    public ICollection<DetallePedido> DetallePedido { get; set; } = new List<DetallePedido>();
    public ICollection<Proforma> Proforma { get; set; } = new List<Proforma>();
    public ICollection<ArchivoAdjunto> ArchivoAdjunto { get; set; } = new List<ArchivoAdjunto>();
    public ICollection<Diseno> Diseno { get; set; } = new List<Diseno>();
    public ICollection<OrdenTrabajo> OrdenTrabajo { get; set; } = new List<OrdenTrabajo>();
    public ICollection<HistorialEstadoPedido> HistorialEstadoPedido { get; set; } = new List<HistorialEstadoPedido>();
}
