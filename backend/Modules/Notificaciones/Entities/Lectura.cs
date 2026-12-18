namespace backend.Modules;

public class LecturaEnvio
{
    public int IdEnvio { get; set; }

    public int IdUsuario { get; set; }

    public DateTime? FechaLectura { get; set; }

    // Relaciones
    public EnvioComunicacion? EnvioComunicacion { get; set; }

    public Usuario? Usuario { get; set; }
}