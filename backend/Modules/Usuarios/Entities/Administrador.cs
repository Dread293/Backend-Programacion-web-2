namespace backend.Modules;

public class Administrador
{
    public int UsuarioId { get; set; }
    public string? NivelAcceso { get; set; }
    public Usuario Usuario { get; set; } = null!;

    // public ICollection<OrdenTrabajo> OrdenesTrabajo { get; set; } = new List<OrdenTrabajo>();

}