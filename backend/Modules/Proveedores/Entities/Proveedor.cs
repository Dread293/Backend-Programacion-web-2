namespace backend.Modules;

public class Proveedor
{
    public int ProveedorId { get; set; }
    public string Nombre { get; set; }
    //public string TipoInsumo { get; set; }
    public string Telefono { get; set; }
    public string Correo { get; set; }
    //public string Estado { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public DateTimeOffset DeletedAt { get; set; }
}
