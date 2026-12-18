using System.ComponentModel.DataAnnotations;

namespace backend.Modules;

public class MaterialCreateDto
{
    [Required]
    [StringLength(150)]
    public string? Nombre { get; set; }

    [StringLength(500)]
    public string? Descripcion { get; set; }

    [StringLength(50)]
    public string? Unidad { get; set; }

    [Range(0, double.MaxValue)]
    public decimal? StockMinimo { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int IdCategoria { get; set; }
}

public class MaterialModifyDto
{
    [Required]
    [StringLength(150)]
    public string? Nombre { get; set; }

    [StringLength(500)]
    public string? Descripcion { get; set; }

    [StringLength(50)]
    public string? Unidad { get; set; }

    [Range(0, double.MaxValue)]
    public decimal? StockMinimo { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int IdCategoria { get; set; }
}

public record MaterialResponseDto(
    int IdMaterial,
    string? Nombre,
    string? Descripcion,
    string? Unidad,
    decimal? StockActual,
    decimal? StockMinimo,
    int IdCategoria,
    DateTime? CreatedAt,
    DateTime? UpdatedAt
);
