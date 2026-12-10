namespace backend.Modules;

public class Cliente
{
    public int ClienteId { get; set; }
    public string Nombre { get; set; }
    public string Empresa { get; set; }
    public string NitCi { get; set; }
    public string Telefono { get; set; }
    public string Correo { get; set; }
    public string Direccion { get; set; }
    public DateTimeOffset FechaRegistro { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public DateTimeOffset DeletedAt { get; set; }
}
