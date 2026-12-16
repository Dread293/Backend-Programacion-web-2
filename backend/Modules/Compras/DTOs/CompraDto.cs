namespace backend.Modules;

public class CompraCreateDto
{
    public string Numero { get; set; } = null!;
    public int ProveedorId { get; set; } //cambio por un campo UID


    public ICollection<DetalleCompraCreateDto> Detalles { get; set; } = new List<DetalleCompraCreateDto>();
}

public class DetalleCompraCreateDto
{
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public int MaterialId { get; set; }//cambio por UID o nombre del material

}

public record CompraModifyDto{

    public string? Numero { get; set; }
    public string? Estado { get; set; }
    public int? ProveedorId { get; set; }
};

public class DetalleCompraModifyDto{

    public int? Cantidad  { get; set; }
    public int? MaterialId { get; set; }
    public decimal? PrecioUnitario { get; set; }
};

public record CompraResponseDto
(
    int CompraId,
    string Numero,
    int ProveedorId,
    string ProveedorNombre,
    DateTimeOffset FechaCompra,
    string Estado,//()
    decimal Total,
    ICollection<DetalleCompraResponseDto> Detalles
);

public record DetalleCompraResponseDto
(
    int DetalleCompraId,
    int MaterialId,
    string? Material,
    int Cantidad,
    decimal PrecioUnitario,
    decimal Subtotal
);
