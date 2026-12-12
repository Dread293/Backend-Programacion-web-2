
using System.ComponentModel.DataAnnotations;
using backend.Modules.Notificaciones.Entities;


namespace backend.Modules.Finanzas.Entities;

//Clase hecha por: Yeltsin Pool Sardina Bautista
public class Pago
{
    [Key]
    public int IdPago { get; set; }

    public DateTime? Fecha { get; set; }

    public decimal? Monto { get; set; }

    public string? Tipo { get; set; }

    public string? Metodo { get; set; }

    // Clave foránea
    public int? IdPedido { get; set; }

    // Relación con Pedido
    public Pedido? Pedido { get; set; }

    // Relación con ReciboInterno
    public ICollection<ReciboInterno> Recibos { get; set; } = new List<ReciboInterno>();
}
