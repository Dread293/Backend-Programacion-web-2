
using System.ComponentModel.DataAnnotations;
using backend.Modules.Comunicaciones.Entities;

namespace backend.Modules.Notificaciones.Entities;

//Clase hecha por: Yeltsin Pool Sardina Bautista

public class NotificacionInterna
{
    [Key]
    public int IdNotificacion { get; set; }

    public string? Tipo { get; set; }

    public string? Mensaje { get; set; }

    public DateTime? Fecha { get; set; }

    public bool Leido { get; set; }

    // Claves foráneas
    public int? IdPedido { get; set; }

    public int? IdUsuario { get; set; }

    public int? IdEnvio { get; set; }

    // Relaciones
    public Pedido? Pedido { get; set; }

    public Usuario? Usuario { get; set; }

    public EnvioComunicacion? EnvioComunicacion { get; set; }
}
