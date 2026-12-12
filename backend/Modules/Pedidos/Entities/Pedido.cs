using backend.Modules.Finanzas.Entities;
using Backend.Modules;

namespace backend.Modules;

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

    // ----- N a 1: este pedido apunta a su padre -----
    // N a 1 (opcional): muchos pedidos -> un cliente
    public Cliente? Cliente { get; set; }
    // N a 1 (opcional): muchos pedidos -> una secretaria
    public Secretaria? Secretaria { get; set; }

    // ----- 1 a N: otras tablas apuntan a este pedido -----
    public ICollection<DetallePedido> Detalles { get; set; } = new List<DetallePedido>();
    public ICollection<Proforma> Proformas { get; set; } = new List<Proforma>();
    public ICollection<Pago> Pagos { get; set; } = new List<Pago>();
    // public ICollection<ArchivoAdjunto> Archivos { get; set; } = new List<ArchivoAdjunto>();
    // public ICollection<Diseno> Disenos { get; set; } = new List<Diseno>();
    // public ICollection<OrdenTrabajo> Ordenes { get; set; } = new List<OrdenTrabajo>();
    // public ICollection<Alerta> Alertas { get; set; } = new List<Alerta>();
    // public ICollection<NotificacionInterna> Notificaciones { get; set; } = new List<NotificacionInterna>();
    // public ICollection<EnvioComunicacion> Comunicaciones { get; set; } = new List<EnvioComunicacion>();
    public ICollection<HistorialEstadoPedido> Historial { get; set; } = new List<HistorialEstadoPedido>();
    // 1 a N: un tipo de trabajo -> muchos detalles de pedido
}