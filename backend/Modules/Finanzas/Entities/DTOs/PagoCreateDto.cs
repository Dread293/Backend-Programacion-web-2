using System.ComponentModel.DataAnnotations;

namespace backend.Modules;

public class PagoCreateDto
{
    public DateTime? Fecha { get; set; }

    [Required]
    [Range(0.01, double.MaxValue)]
    public decimal Monto { get; set; }

    [Required]
    public string Tipo { get; set; } = string.Empty;

    [Required]
    public string Metodo { get; set; } = string.Empty;

    public int? IdPedido { get; set; }
}