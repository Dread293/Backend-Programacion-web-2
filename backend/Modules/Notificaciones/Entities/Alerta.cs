
using System.ComponentModel.DataAnnotations;

namespace backend.Modules.Notificaciones.Entities;

//Clase hecha por: Yeltsin Pool Sardina Bautista

public class Alerta
{
    [Key]
    public int IdAlerta { get; set; }

    public string? Tipo { get; set; }

    public string? NivelUrgencia { get; set; }

    public DateTime? FechaGeneracion { get; set; }

    public string? Estado { get; set; }

    // Clave foránea
    public int? IdPedido { get; set; }

    // Relación con Pedido
    public Pedido? Pedido { get; set; }
}
