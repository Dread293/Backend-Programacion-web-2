namespace backend.Modules;

public class EquipoTaller
{
    public int IdEquipo { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string? Marca { get; set; }
    public DateOnly? FechaAdquisicion { get; set; }
    public string Estado { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public int? IdUsuarioResponsable { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    // N a 1 (opcional): muchos equipos -> un trabajador de taller responsable
    public PersonalTaller? Responsable { get; set; }
}