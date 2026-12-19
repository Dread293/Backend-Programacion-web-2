using backend.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Modules;

[Authorize(Roles = "Administrador,Secretaria")]
[Route("api/[controller]")]
[ApiController]
public class ClienteController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ClienteController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<ActionResult<ClienteResponseDto>> CrearCliente(ClienteCreateDto dto)
    {
        var cliente = new Cliente
        {
            Nombre = Limpiar(dto.Nombre),
            Empresa = Limpiar(dto.Empresa),
            NitCi = Limpiar(dto.NitCi),
            Telefono = Limpiar(dto.Telefono),
            Correo = Limpiar(dto.Correo),
            Direccion = Limpiar(dto.Direccion),
            FechaRegistro = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };

        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(ObtenerClientePorId),
            new { idCliente = cliente.IdCliente }, Mapear(cliente));
    }

    [HttpGet]
    public async Task<ActionResult<List<ClienteResponseDto>>> ObtenerClientes()
    {
        var clientes = await _context.Clientes
            .AsNoTracking()
            .Where(c => c.DeletedAt == null)
            .OrderBy(c => c.Nombre)
            .ToListAsync();

        return Ok(clientes.Select(Mapear).ToList());
    }

    [HttpGet("{idCliente:int}")]
    public async Task<ActionResult<ClienteResponseDto>> ObtenerClientePorId(int idCliente)
    {
        var cliente = await _context.Clientes.AsNoTracking()
            .FirstOrDefaultAsync(c => c.IdCliente == idCliente && c.DeletedAt == null);

        if (cliente == null)
            return NotFound(new { mensaje = "No se encontró el cliente." });

        return Ok(Mapear(cliente));
    }

    [HttpPatch("{idCliente:int}")]
    public async Task<ActionResult<ClienteResponseDto>> ModificarCliente(
        int idCliente, ClienteModifyDto dto)
    {
        var cliente = await _context.Clientes
            .FirstOrDefaultAsync(c => c.IdCliente == idCliente && c.DeletedAt == null);

        if (cliente == null)
            return NotFound(new { mensaje = "No se encontró el cliente." });

        cliente.Nombre = Limpiar(dto.Nombre);
        cliente.Empresa = Limpiar(dto.Empresa);
        cliente.NitCi = Limpiar(dto.NitCi);
        cliente.Telefono = Limpiar(dto.Telefono);
        cliente.Correo = Limpiar(dto.Correo);
        cliente.Direccion = Limpiar(dto.Direccion);
        cliente.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return Ok(Mapear(cliente));
    }
    
    [Authorize(Roles = "Administrador")]
    [HttpDelete("{idCliente:int}")]
    public async Task<IActionResult> EliminarCliente(int idCliente)
    {
        var cliente = await _context.Clientes
            .FirstOrDefaultAsync(c => c.IdCliente == idCliente && c.DeletedAt == null);

        if (cliente == null)
            return NotFound(new { mensaje = "No se encontró el cliente." });

        // Baja lógica: conserva los pedidos y el historial asociados.
        cliente.DeletedAt = DateTime.UtcNow;
        cliente.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("{idCliente:int}/pedidos")]
    public async Task<ActionResult<ClienteConPedidosResponseDto>> ObtenerPedidosCliente(int idCliente)
    {
        var cliente = await _context.Clientes.AsNoTracking()
            .FirstOrDefaultAsync(c => c.IdCliente == idCliente && c.DeletedAt == null);

        if (cliente == null)
            return NotFound(new { mensaje = "No se encontró el cliente." });

        var pedidos = await _context.Pedidos.AsNoTracking()
            .Where(p => p.IdCliente == idCliente)
            .OrderByDescending(p => p.FechaPedido)
            .Select(p => new ClientePedidoResumenDto(
                p.IdPedido, p.Codigo, p.FechaPedido, p.FechaEntrega,
                p.Estado, p.Prioridad, p.Total, p.Saldo))
            .ToListAsync();

        return Ok(new ClienteConPedidosResponseDto(Mapear(cliente), pedidos));
    }

    private static ClienteResponseDto Mapear(Cliente c) => new(
        c.IdCliente, c.Nombre, c.Empresa, c.NitCi, c.Telefono,
        c.Correo, c.Direccion, c.FechaRegistro, c.CreatedAt, c.UpdatedAt);

    private static string? Limpiar(string? valor) =>
        string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
}
