namespace backend.Modules;

public class EnvioComunicacionResponseDto
{
    public int IdEnvio { get; set; }

    public int IdUsuarioRemitente { get; set; }

    public int? IdUsuarioDestinatario { get; set; }

    public int? IdRolDestino { get; set; }

    public int? IdPedido { get; set; }

    public string TipoAlcance { get; set; } = "GENERAL";

    public string? Canal { get; set; }

    public string? Destinatario { get; set; }

    public string? Asunto { get; set; }

    public string? Mensaje { get; set; }

    public DateTime? FechaEnvio { get; set; }

    public string? Estado { get; set; }

    public bool Leido { get; set; }

    public DateTime? FechaLectura { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
