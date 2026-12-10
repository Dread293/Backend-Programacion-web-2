namespace backend.Modules;

public class CategoriaMaterial
{
    public int CategoriaMaterialId { get; set; }
    public string Nombre { get; set; }
    public string Descripcion { get; set; }
    //public string Estado { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public DateTimeOffset DeletedAt { get; set; }
}
