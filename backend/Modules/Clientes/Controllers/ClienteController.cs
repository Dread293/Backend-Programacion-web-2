// Ruta: Modules/Clientes/Controllers/ClienteController.cs
using Backend.Data;
using Backend.Modules.Clientes.DTOs;
using Backend.Modules.Clientes.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.Clientes.Controllers;

[ApiController]
[Route("api/cliente")]
public class ClienteController : ControllerBase
{
    private readonly AppDbContext _context;

    public ClienteController(AppDbContext context)
    {
        _context = context;
    }

    // LISTAR CLIENTES ACTIVOS
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClienteResponseDTO>>> GetAll()
    {
        var clientes = await _context.Cliente
            .AsNoTracking()
            .Where(x => x.DeletedAt == null)
            .OrderBy(x => x.IdCliente)
            .ToListAsync();

        return Ok(clientes.Select(ToResponse));
    }

    // CONSULTAR UN CLIENTE
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClienteResponseDTO>> GetById(int id)
    {
        var cliente = await _context.Cliente
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.IdCliente == id && x.DeletedAt == null);

        if (cliente is null)
            return NotFound(new { message = "Cliente no encontrado." });

        return Ok(ToResponse(cliente));
    }

    // CONSULTAR LOS PEDIDOS DE UN CLIENTE
    [HttpGet("{id:int}/pedidos")]
    public async Task<ActionResult<ClienteConPedidosResponseDTO>> GetPedidos(int id)
    {
        var cliente = await _context.Cliente.AsNoTracking()
            .FirstOrDefaultAsync(x => x.IdCliente == id && x.DeletedAt == null);

        if (cliente is null)
            return NotFound(new { message = "Cliente no encontrado." });

        var pedidos = await _context.Pedido.AsNoTracking()
            .Where(p => p.IdCliente == id)
            .OrderByDescending(p => p.FechaPedido)
            .Select(p => new PedidoClienteResumenDTO(
                p.IdPedido,
                p.Codigo,
                p.FechaPedido,
                p.FechaEntrega,
                p.Estado,
                p.Prioridad,
                p.Total,
                p.Saldo
            ))
            .ToListAsync();

        var response = new ClienteConPedidosResponseDTO(
            cliente.IdCliente,
            cliente.Nombre,
            cliente.Empresa,
            cliente.NitCi,
            pedidos
        );

        return Ok(response);
    }

    // REGISTRAR CLIENTE
    [HttpPost]
    public async Task<ActionResult<ClienteResponseDTO>> Create([FromBody] ClienteCreateDTO dto)
    {
        var cliente = new Cliente
        {
            Nombre = Clean(dto.Nombre),
            Empresa = Clean(dto.Empresa),
            NitCi = Clean(dto.NitCi),
            Telefono = Clean(dto.Telefono),
            Correo = Clean(dto.Correo),
            Direccion = Clean(dto.Direccion),
            FechaRegistro = dto.FechaRegistro ?? DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            DeletedAt = null
        };

        _context.Cliente.Add(cliente);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = cliente.IdCliente }, ToResponse(cliente));
    }

    // ACTUALIZAR DATOS DEL CLIENTE
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] ClienteUpdateDTO dto)
    {
        var cliente = await _context.Cliente
            .FirstOrDefaultAsync(x => x.IdCliente == id && x.DeletedAt == null);

        if (cliente is null)
            return NotFound(new { message = "Cliente no encontrado." });

        cliente.Nombre = Clean(dto.Nombre);
        cliente.Empresa = Clean(dto.Empresa);
        cliente.NitCi = Clean(dto.NitCi);
        cliente.Telefono = Clean(dto.Telefono);
        cliente.Correo = Clean(dto.Correo);
        cliente.Direccion = Clean(dto.Direccion);
        cliente.FechaRegistro = dto.FechaRegistro;
        cliente.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Cliente actualizado correctamente.",
            data = ToResponse(cliente)
        });
    }

    // ELIMINACIÓN LÓGICA: CONSERVA EL HISTORIAL Y LOS PEDIDOS DEL CLIENTE
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var cliente = await _context.Cliente
            .FirstOrDefaultAsync(x => x.IdCliente == id && x.DeletedAt == null);

        if (cliente is null)
            return NotFound(new { message = "Cliente no encontrado." });

        cliente.DeletedAt = DateTime.UtcNow;
        cliente.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Cliente eliminado lógicamente. Sus pedidos e historial se conservaron." });
    }

    private static string? Clean(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static ClienteResponseDTO ToResponse(Cliente cliente)
        => new(
            cliente.IdCliente,
            cliente.Nombre,
            cliente.Empresa,
            cliente.NitCi,
            cliente.Telefono,
            cliente.Correo,
            cliente.Direccion,
            cliente.FechaRegistro,
            cliente.CreatedAt,
            cliente.UpdatedAt
        );
}
