namespace backend.Modules;

public class Disenador
{
    public int UsuarioId { get; set; }
    public string? Especialidad { get; set; }
    public string? Software { get; set; }

    // Relaciones
    public Usuario Usuario { get; set; } = null!;
    // public ICollection<Diseno> Disenos { get; set; } = new List<Diseno>();
}