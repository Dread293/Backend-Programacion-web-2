using System.ComponentModel.DataAnnotations;

namespace backend.Modules;

public class ClienteCreateDto
{
    [StringLength(150)]
    public string? Nombre { get; set; }

    [StringLength(150)]
    public string? Empresa { get; set; }

    [StringLength(30)]
    public string? NitCi { get; set; }

    [StringLength(30)]
    public string? Telefono { get; set; }

    [EmailAddress]
    [StringLength(150)]
    public string? Correo { get; set; }

    [StringLength(250)]
    public string? Direccion { get; set; }
}

public class ClienteModifyDto
{
    [StringLength(150)]
    public string? Nombre { get; set; }

    [StringLength(150)]
    public string? Empresa { get; set; }

    [StringLength(30)]
    public string? NitCi { get; set; }

    [StringLength(30)]
    public string? Telefono { get; set; }

    [EmailAddress]
    [StringLength(150)]
    public string? Correo { get; set; }

    [StringLength(250)]
    public string? Direccion { get; set; }
}

public record ClienteResponseDto(
    int IdCliente,
    string? Nombre,
    string? Empresa,
    string? NitCi,
    string? Telefono,
    string? Correo,
    string? Direccion,
    DateTime? FechaRegistro,
    DateTime? CreatedAt,
    DateTime? UpdatedAt
);

public record ClientePedidoResumenDto(
    int IdPedido,
    string? Codigo,
    DateTime? FechaPedido,
    DateTime? FechaEntrega,
    string? Estado,
    string? Prioridad,
    decimal? Total,
    decimal? Saldo
);

public record ClienteConPedidosResponseDto(
    ClienteResponseDto Cliente,
    ICollection<ClientePedidoResumenDto> Pedidos
);
