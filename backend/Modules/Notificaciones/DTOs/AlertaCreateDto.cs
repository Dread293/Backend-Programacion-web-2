using System.ComponentModel.DataAnnotations;

namespace backend.Modules;

public class AlertaCreateDto
{
    [Required]
    public string Tipo { get; set; } = string.Empty;

    [Required]
    public string NivelUrgencia { get; set; } = string.Empty;

    public string? Estado { get; set; }

    public int? IdPedido { get; set; }
}
