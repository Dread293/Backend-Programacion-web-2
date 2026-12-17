namespace backend.Modules;

public class Proveedor
{
    public int ProveedorId { get; set; }
    public string Nombre { get; set; }
    public string TipoInsumo { get; set; }//()
    public string? Telefono { get; set; }
    public string? Correo { get; set; }
    public string Estado { get; set; }//()
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }


    public ICollection<ProveedorMaterial> ProveedorMateriales { get; set; } = new List<ProveedorMaterial>();

    public Proveedor(string nombre, string tipoInsumo, string? telefono = null, string? correo = null)
    {
        Nombre = nombre;
        TipoInsumo = tipoInsumo;
        Telefono = telefono;
        Correo = correo;

        Estado = "Activo";//Posible cambio con enums
        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = null;
        DeletedAt = null;
    }
}
