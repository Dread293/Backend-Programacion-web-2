namespace backend.Modules;

public class CategoriaMaterial
{
    public int CategoriaMaterialId { get; set; }

    public string Nombre { get; set; } = null!;
    public string? Descripcion { get; set; }

    public short Estado { get; set; }

    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }

    // Una categoría puede tener muchos materiales
    public ICollection<Material> Materiales { get; set; } = new List<Material>();
}