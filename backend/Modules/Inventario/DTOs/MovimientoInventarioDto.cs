using System.ComponentModel.DataAnnotations;

namespace backend.Modules;

public class MovimientoInventarioCreateDto
{
    [Required]
    [RegularExpression("^(Entrada|Salida)$", ErrorMessage = "El tipo debe ser Entrada o Salida.")]
    public string Tipo { get; set; } = string.Empty;

    [Required]
    [Range(typeof(decimal), "0.01", "79228162514264337593543950335")]
    public decimal Cantidad { get; set; }

    [StringLength(500)]
    public string? Motivo { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int IdMaterial { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int IdAlmacen { get; set; }

    public int? IdTarea { get; set; }

    public int? IdUsuarioTaller { get; set; }
}

public record MovimientoInventarioResponseDto(
    int IdMovimiento,
    string? Tipo,
    decimal? Cantidad,
    DateTime? Fecha,
    string? Motivo,
    int? IdMaterial,
    string? NombreMaterial,
    int? IdAlmacen,
    string? NombreAlmacen,
    int? IdTarea,
    int? IdUsuarioTaller
);
