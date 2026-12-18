using System.ComponentModel.DataAnnotations;

namespace backend.Modules;

public class AlmacenCreateDto
{
    [Required]
    [StringLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Ubicacion { get; set; }

    [StringLength(150)]
    public string? Responsable { get; set; }

    public bool Estado { get; set; } = true;
}

public class AlmacenModifyDto
{
    [Required]
    [StringLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Ubicacion { get; set; }

    [StringLength(150)]
    public string? Responsable { get; set; }

    public bool Estado { get; set; }
}

public record AlmacenResponseDto(
    int IdAlmacen,
    string Nombre,
    string? Ubicacion,
    string? Responsable,
    bool Estado,
    DateTime? CreatedAt,
    DateTime? UpdatedAt
);

public record StockAlmacenResponseDto(
    int IdStock,
    int IdAlmacen,
    int IdMaterial,
    string? NombreMaterial,
    string? Unidad,
    decimal Cantidad,
    decimal StockMinimo
);
