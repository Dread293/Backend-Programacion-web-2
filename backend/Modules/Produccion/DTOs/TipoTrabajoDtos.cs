using System.ComponentModel.DataAnnotations;
namespace backend.Modules;
public class TipoTrabajoCreateDto
{
    [Required, StringLength(120)] public string Nombre { get; set; } = string.Empty;
    [StringLength(30)] public string? UnidadMedida { get; set; }
    [Range(typeof(decimal), "0", "999999999999")] public decimal? PrecioBase { get; set; }
    [StringLength(30)] public string? Estado { get; set; }
}
public class TipoTrabajoUpdateDto : TipoTrabajoCreateDto { }
public class TipoTrabajoResponseDto
{
    public int IdTipoTrabajo { get; set; } public string? Nombre { get; set; } public string? UnidadMedida { get; set; }
    public decimal? PrecioBase { get; set; } public string? Estado { get; set; }
    public DateTime? CreatedAt { get; set; } public DateTime? UpdatedAt { get; set; }
}
