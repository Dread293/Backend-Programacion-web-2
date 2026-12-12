// Ruta: Modules/Pedidos/models/DetallePedido.cs
namespace Backend.Modules.Pedidos.Models;

public class DetallePedido
{
    public int IdDetalle { get; set; }
    public string? Descripcion { get; set; }
    public decimal? Cantidad { get; set; }
    public decimal? Ancho { get; set; }
    public decimal? Alto { get; set; }
    public decimal? Profundidad { get; set; }
    public string? UnidadMedida { get; set; }
    public decimal? PrecioUnitario { get; set; }
    public decimal? MedidaCalculada { get; set; }
    public decimal? Subtotal { get; set; }
    public int? IdPedido { get; set; }
    public int? IdTipoTrabajo { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Pedido? Pedido { get; set; }
    public TipoTrabajo? TipoTrabajo { get; set; }
}
