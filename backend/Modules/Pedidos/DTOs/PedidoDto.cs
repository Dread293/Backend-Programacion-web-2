using System.ComponentModel.DataAnnotations;

namespace backend.Modules;

public class PedidoCreateDto
{
    [StringLength(50)]
    public string? Codigo { get; set; }
    public DateTime? FechaPedido { get; set; }
    public DateTime? FechaEntrega { get; set; }
    [StringLength(30)]
    public string? Estado { get; set; }
    [StringLength(30)]
    public string? Prioridad { get; set; }
    public decimal? Total { get; set; }
    public decimal? Saldo { get; set; }
    public int? IdCliente { get; set; }
    public int? IdSecretaria { get; set; }
    public List<DetallePedidoItemDto> Detalles { get; set; } = new();
}

public class PedidoModifyDto
{
    [StringLength(50)]
    public string? Codigo { get; set; }
    public DateTime? FechaPedido { get; set; }
    public DateTime? FechaEntrega { get; set; }
    [StringLength(30)]
    public string? Prioridad { get; set; }
    public decimal? Total { get; set; }
    public decimal? Saldo { get; set; }
    public int? IdCliente { get; set; }
    public int? IdSecretaria { get; set; }
}

public class PedidoCambiarEstadoDto
{
    [Required]
    [StringLength(30)]
    public string EstadoNuevo { get; set; } = string.Empty;

    [Required]
    [Range(1, int.MaxValue)]
    public int IdUsuario { get; set; }

    [StringLength(500)]
    public string? Observacion { get; set; }
}

public record PedidoResponseDto(
    int IdPedido, string? Codigo, DateTime? FechaPedido, DateTime? FechaEntrega,
    string? Estado, string? Prioridad, decimal? Total, decimal? Saldo,
    int? DiasRestantes, int? IdCliente, int? IdSecretaria,
    ICollection<DetallePedidoResponseDto> Detalles,
    ICollection<HistorialEstadoPedidoResponseDto> Historial
);
