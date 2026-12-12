// Ruta: Modules/Pedidos/models/Proforma.cs
namespace Backend.Modules.Pedidos.Models;

public class Proforma
{
    public int IdProforma { get; set; }
    public string? Numero { get; set; }
    public DateTime? FechaEmision { get; set; }
    public int? ValidezDias { get; set; }
    public string? ArchivoPdf { get; set; }
    public string? Estado { get; set; }
    public int? IdPedido { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Pedido? Pedido { get; set; }
}
