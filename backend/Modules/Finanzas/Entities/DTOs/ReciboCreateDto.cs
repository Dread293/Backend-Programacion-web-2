using System.ComponentModel.DataAnnotations;

namespace backend.Modules;

public class ReciboCreateDto
{
    [Required]
    public string Numero { get; set; } = string.Empty;

    public DateTime? FechaEmision { get; set; }

    public string? ArchivoPdf { get; set; }

    [Required]
    public int IdPago { get; set; }
}