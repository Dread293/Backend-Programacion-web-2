
using System.ComponentModel.DataAnnotations;

namespace backend.Modules.Finanzas.Entities;

//Clase hecha por: Yeltsin Pool Sardina Bautista
public class ReciboInterno
{
    [Key]
    public int IdRecibo { get; set; }

    public string? Numero { get; set; }

    public DateTime? FechaEmision { get; set; }

    public string? ArchivoPdf { get; set; }

    // Clave foránea
    public int? IdPago { get; set; }

    // Relación con Pago
    public Pago? Pago { get; set; }
}
