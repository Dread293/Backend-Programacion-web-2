namespace backend.Modules;

public class TipoTrabajo
{
    public int IdTipoTrabajo { get; set; }
    public string? Nombre { get; set; }
    public string? UnidadMedida { get; set; }
    public decimal? PrecioBase { get; set; }
    public string? Estado { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    // 1 a N: un tipo de trabajo -> muchos detalles de pedido
    public ICollection<DetallePedido> Detalles { get; set; } = new List<DetallePedido>();
}