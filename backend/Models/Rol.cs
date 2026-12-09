namespace backend.Models;

public class Rol
{
    public int RolId { get; set; }
    public string Nombre { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public DateTimeOffset DeletedAt { get; set; }
}
