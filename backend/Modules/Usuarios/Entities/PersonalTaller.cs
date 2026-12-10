namespace backend.Modules;

public class PersonalTaller
{
    public int UsuarioId { get; set; }
    public string? Especialidad { get; set; }
    public string? Turno { get; set; }

    // Relaciones
    public Usuario Usuario { get; set; } = null!;
    // public ICollection<OrdenTrabajo> OrdenesTrabajo { get; set; } = new List<OrdenTrabajo>();
    // public ICollection<MovimientoInventario> MovimientosInventario { get; set; } = new List<MovimientoInventario>();
    // public ICollection<EquipoTaller> Equipos { get; set; } = new List<EquipoTaller>();
}