using System.ComponentModel.DataAnnotations;
namespace backend.Modules;
public class EquipoTallerCreateDto
{
    [Required, StringLength(30)] public string Codigo { get; set; }=string.Empty;
    [Required, StringLength(100)] public string Nombre { get; set; }=string.Empty;
    [StringLength(100)] public string? Marca { get; set; }
    public DateOnly? FechaAdquisicion { get; set; }
    [Required, StringLength(30)] public string Estado { get; set; }=string.Empty;
    public string? Descripcion { get; set; }
    [Range(1,int.MaxValue)] public int? IdUsuarioResponsable { get; set; }
}
public class EquipoTallerUpdateDto : EquipoTallerCreateDto { }
public class EquipoTallerResponseDto
{
    public int IdEquipo { get; set; } public string Codigo { get; set; }=string.Empty; public string Nombre { get; set; }=string.Empty;
    public string? Marca { get; set; } public DateOnly? FechaAdquisicion { get; set; } public string Estado { get; set; }=string.Empty;
    public string? Descripcion { get; set; } public int? IdUsuarioResponsable { get; set; } public string? NombreResponsable { get; set; }
    public DateTime? CreatedAt { get; set; } public DateTime? UpdatedAt { get; set; }
}
