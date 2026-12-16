namespace backend.Modules;

public class NotificacionResponseDto
{
    public int IdNotificacion { get; set; }

    public string? Tipo { get; set; }

    public string? Mensaje { get; set; }

    public DateTime? Fecha { get; set; }

    public bool Leido { get; set; }

    public int? IdPedido { get; set; }

    public int? IdUsuario { get; set; }
}
