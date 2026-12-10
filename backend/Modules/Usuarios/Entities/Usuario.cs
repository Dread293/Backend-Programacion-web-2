
namespace backend.Modules;

public class Usuario
{
    public int UsuarioId { get; set; }
    public string Nombre { get; set; }
    public string Correo { get; set; }
    public string Telefono { get; set; }
    public string Contrasena { get; set; }
    //public string Estado { get; set; }
    public DateTimeOffset UltimoAcceso { get; set; }
    //public string Rol { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public DateTimeOffset DeletedAt { get; set; }

    public int RolId { get; set; }
    public Rol Rol { get; set; }
}
