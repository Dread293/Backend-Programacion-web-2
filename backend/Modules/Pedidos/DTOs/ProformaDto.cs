using System.ComponentModel.DataAnnotations;

namespace backend.Modules;

public class ProformaCreateDto
{
    [StringLength(50)]
    public string? Numero { get; set; }
    public DateTime? FechaEmision { get; set; }
    [Range(1, 3650)]
    public int? ValidezDias { get; set; }
    [StringLength(500)]
    public string? ArchivoPdf { get; set; }
    [StringLength(30)]
    public string? Estado { get; set; }
    [Required]
    [Range(1, int.MaxValue)]
    public int? IdPedido { get; set; }
}

public class ProformaModifyDto
{
    [StringLength(50)]
    public string? Numero { get; set; }
    public DateTime? FechaEmision { get; set; }
    [Range(1, 3650)]
    public int? ValidezDias { get; set; }
    [StringLength(500)]
    public string? ArchivoPdf { get; set; }
    [StringLength(30)]
    public string? Estado { get; set; }
}

public record ProformaResponseDto(
    int IdProforma, string? Numero, DateTime? FechaEmision,
    int? ValidezDias, string? ArchivoPdf, string? Estado, int? IdPedido
);
