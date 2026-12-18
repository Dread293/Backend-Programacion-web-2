using System.ComponentModel.DataAnnotations;

namespace backend.Modules;

public class CategoriaMaterialCreateDto
{
    [Required]
    [StringLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Descripcion { get; set; }

    public bool Estado { get; set; } = true;
}

public class CategoriaMaterialModifyDto
{
    [Required]
    [StringLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Descripcion { get; set; }

    public bool Estado { get; set; }
}

public record CategoriaMaterialResponseDto(
    int IdCategoria,
    string Nombre,
    string? Descripcion,
    bool Estado,
    DateTime? CreatedAt,
    DateTime? UpdatedAt
);
