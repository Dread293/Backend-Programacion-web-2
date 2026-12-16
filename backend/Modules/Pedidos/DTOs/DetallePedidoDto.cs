using System.ComponentModel.DataAnnotations;

namespace backend.Modules;

public class DetallePedidoItemDto
{
    [StringLength(1000)]
    public string? Descripcion { get; set; }
    [Range(typeof(decimal), "0.0001", "999999999")]
    public decimal? Cantidad { get; set; }
    public decimal? Ancho { get; set; }
    public decimal? Alto { get; set; }
    public decimal? Profundidad { get; set; }
    [StringLength(30)]
    public string? UnidadMedida { get; set; }
    public decimal? PrecioUnitario { get; set; }
    public decimal? MedidaCalculada { get; set; }
    public decimal? Subtotal { get; set; }
    public int? IdTipoTrabajo { get; set; }
}

public class DetallePedidoCreateDto : DetallePedidoItemDto { }

public class DetallePedidoModifyDto
{
    [StringLength(1000)]
    public string? Descripcion { get; set; }
    public decimal? Cantidad { get; set; }
    public decimal? Ancho { get; set; }
    public decimal? Alto { get; set; }
    public decimal? Profundidad { get; set; }
    [StringLength(30)]
    public string? UnidadMedida { get; set; }
    public decimal? PrecioUnitario { get; set; }
    public decimal? MedidaCalculada { get; set; }
    public decimal? Subtotal { get; set; }
    public int? IdTipoTrabajo { get; set; }
}

public record DetallePedidoResponseDto(
    int IdDetalle, string? Descripcion, decimal? Cantidad,
    decimal? Ancho, decimal? Alto, decimal? Profundidad,
    string? UnidadMedida, decimal? PrecioUnitario,
    decimal? MedidaCalculada, decimal? Subtotal, int? IdTipoTrabajo
);
