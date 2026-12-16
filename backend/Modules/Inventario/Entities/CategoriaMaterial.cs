namespace backend.Modules;

public class CategoriaMaterial
{
    public int IdCategoria { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public bool Estado { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    // 1 a N: una categoría -> muchos materiales
    public ICollection<Material> Materiales { get; set; } = new List<Material>();
}