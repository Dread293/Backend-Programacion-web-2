
using System.ComponentModel.DataAnnotations;

namespace backend.Modules;

public class EnvioComunicacionCreateDto
{
    public int? IdUsuarioDestinatario { get; set; }

    public int? IdRolDestino { get; set; }

    public int? IdPedido { get; set; }

    [Required]
    public string TipoAlcance { get; set; } = "GENERAL";

    public string? Canal { get; set; }

    public string? Destinatario { get; set; }

    public string? Asunto { get; set; }

    public string? Mensaje { get; set; }

    public string? Estado { get; set; }
}
