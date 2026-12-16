using System.ComponentModel.DataAnnotations;
namespace backend.Modules;

public class OrdenTrabajoCreateDto
{
    [StringLength(100)] public string? TipoTarea { get; set; }
    [StringLength(30)] public string? Estado { get; set; }
    public DateTime? FechaAsignacion { get; set; }
    public DateTime? FechaFin { get; set; }
    [Range(typeof(decimal), "0", "100")] public decimal? AvancePct { get; set; }
    [Range(1, int.MaxValue)] public int? IdPedido { get; set; }
    [Range(1, int.MaxValue)] public int? IdUsuarioAsigna { get; set; }
    [Range(1, int.MaxValue)] public int? IdUsuarioEjecuta { get; set; }
}
public class OrdenTrabajoUpdateDto : OrdenTrabajoCreateDto { }
public class ActualizarAvanceOrdenDto
{
    [Range(typeof(decimal), "0", "100")] public decimal AvancePct { get; set; }
    [StringLength(30)] public string? Estado { get; set; }
    public DateTime? FechaFin { get; set; }
}
public class OrdenTrabajoResponseDto
{
    public int IdTarea { get; set; } public string? TipoTarea { get; set; } public string? Estado { get; set; }
    public DateTime? FechaAsignacion { get; set; } public DateTime? FechaFin { get; set; } public decimal? AvancePct { get; set; }
    public int? IdPedido { get; set; } public int? IdUsuarioAsigna { get; set; } public int? IdUsuarioEjecuta { get; set; }
    public string? NombreEjecutor { get; set; } public DateTime? CreatedAt { get; set; } public DateTime? UpdatedAt { get; set; }
}
