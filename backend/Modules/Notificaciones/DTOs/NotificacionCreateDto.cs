
using System.ComponentModel.DataAnnotations;

namespace backend.Modules;

public class NotificacionCreateDto
{
    [Required]
    public string Tipo { get; set; } = string.Empty;

    [Required]
    public string Mensaje { get; set; } = string.Empty;

    public int? IdPedido { get; set; }

    [Required]
    public int IdUsuario { get; set; }
}
