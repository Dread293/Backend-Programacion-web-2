// Ruta: Modules/Clientes/DTOs/ClienteDTOs.cs
using System.ComponentModel.DataAnnotations;

namespace Backend.Modules.Clientes.DTOs;

public class ClienteCreateDTO
{
    [MaxLength(120)]
    public string? Nombre { get; set; }

    [MaxLength(150)]
    public string? Empresa { get; set; }

    [MaxLength(30)]
    public string? NitCi { get; set; }

    [MaxLength(30)]
    public string? Telefono { get; set; }

    [EmailAddress]
    [MaxLength(150)]
    public string? Correo { get; set; }

    [MaxLength(255)]
    public string? Direccion { get; set; }

    public DateTime? FechaRegistro { get; set; }
}

public class ClienteUpdateDTO
{
    [MaxLength(120)]
    public string? Nombre { get; set; }

    [MaxLength(150)]
    public string? Empresa { get; set; }

    [MaxLength(30)]
    public string? NitCi { get; set; }

    [MaxLength(30)]
    public string? Telefono { get; set; }

    [EmailAddress]
    [MaxLength(150)]
    public string? Correo { get; set; }

    [MaxLength(255)]
    public string? Direccion { get; set; }

    public DateTime? FechaRegistro { get; set; }
}

public record ClienteResponseDTO(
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

public record ClienteConPedidosResponseDTO(
    int IdCliente,
    string? Nombre,
    string? Empresa,
    string? NitCi,
    IEnumerable<PedidoClienteResumenDTO> Pedidos
);

public record PedidoClienteResumenDTO(
    int IdPedido,
    string? Codigo,
    DateTime? FechaPedido,
    DateTime? FechaEntrega,
    string? Estado,
    string? Prioridad,
    decimal? Total,
    decimal? Saldo
);
