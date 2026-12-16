using System.ComponentModel.DataAnnotations;

namespace backend.Modules;

public class AlertaUpdateDto
{
    [Required]
    public string Tipo { get; set; } = string.Empty;

    [Required]
    public string NivelUrgencia { get; set; } = string.Empty;

    [Required]
    public string Estado { get; set; } = string.Empty;

    public int? IdPedido { get; set; }
}
