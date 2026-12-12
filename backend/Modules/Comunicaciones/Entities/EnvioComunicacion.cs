
using System.ComponentModel.DataAnnotations;
using backend.Modules.Finanzas.Entities;
using backend.Modules.Notificaciones.Entities;

namespace backend.Modules.Comunicaciones.Entities;

//Clase hecha por: Yeltsin Pool Sardina Bautista
public class EnvioComunicacion
{
    [Key]
    public int IdEnvio { get; set; }

    // Claves foráneas
    public int IdUsuarioRemitente { get; set; }

    public int? IdUsuarioDestinatario { get; set; }

    public int? IdRolDestino { get; set; }

    public int? IdPedido { get; set; }

    // Información del mensaje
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

    // Relaciones
    public Usuario? Remitente { get; set; }

    public Usuario? UsuarioDestinatario { get; set; }

    public Rol? RolDestino { get; set; }

    public Pedido? Pedido { get; set; }

    public ICollection<NotificacionInterna> NotificacionesInternas { get; set; } = new List<NotificacionInterna>();
}
