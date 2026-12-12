using System;

namespace backend.Modules;

public class CompraCreateDto
{
    public string Numero { get; set; }
    public int ProveedorId { get; set; } //cambio por un campo UID


    public ICollection<DetalleCompraCreateDto> Detalles { get; set; }
}

public class DetalleCompraCreateDto
{
    public int Cantidad { get; set; }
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
};

public record CompraResponseDto
(
    string Numero,
    DateTimeOffset FechaCompra,
    string Estado,//()
    decimal Total,
    ICollection<DetalleCompraResponseDto> Detalles
);

public record DetalleCompraResponseDto
(
    int Cantidad,
    decimal PrecioUnitario,
    decimal Subtotal,

    string Material
);