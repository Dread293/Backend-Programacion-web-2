namespace backend.Modules;

public class MovimientoInventario
{
    public int MovimientoInventarioId { get; set; }

    public string? Tipo { get; set; }
    public decimal Cantidad { get; set; }
    public DateTimeOffset? Fecha { get; set; }
    public string? Motivo { get; set; }

    public int? TareaId { get; set; }
    public int? MaterialId { get; set; }
    public int? UsuarioTallerId { get; set; }

    // Relaciones
    public Material? Material { get; set; }
    public PersonalTaller? PersonalTaller { get; set; }
}