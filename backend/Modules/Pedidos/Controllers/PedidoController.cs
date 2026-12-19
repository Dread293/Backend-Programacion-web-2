using backend.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Modules;
[Authorize]
[Route("api/[controller]")]
[ApiController]
public class PedidoController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public PedidoController(ApplicationDbContext context)
    {
        _context = context;
    }

    [Authorize(Roles = "Administrador,Secretaria")]
    [HttpPost]
    public async Task<ActionResult<PedidoResponseDto>> CrearPedido(PedidoCreateDto dto)
    {
        if (dto.IdCliente.HasValue &&
            !await _context.Clientes.AnyAsync(c => c.IdCliente == dto.IdCliente && c.DeletedAt == null))
            return BadRequest(new { mensaje = "El cliente indicado no existe o está eliminado." });

        if (dto.IdSecretaria.HasValue &&
            !await _context.Secretarias.AnyAsync(s => s.UsuarioId == dto.IdSecretaria.Value))
            return BadRequest(new { mensaje = "La secretaria indicada no existe." });

        var tiposSolicitados = dto.Detalles
            .Where(d => d.IdTipoTrabajo.HasValue)
            .Select(d => d.IdTipoTrabajo!.Value)
            .Distinct()
            .ToList();

        if (tiposSolicitados.Count > 0)
        {
            var tiposExistentes = await _context.TiposTrabajo
                .Where(t => tiposSolicitados.Contains(t.IdTipoTrabajo))
                .Select(t => t.IdTipoTrabajo)
                .ToListAsync();

            if (tiposExistentes.Count != tiposSolicitados.Count)
                return BadRequest(new { mensaje = "Uno o más tipos de trabajo no existen." });
        }

        await using var tx = await _context.Database.BeginTransactionAsync();

        var pedido = new Pedido
        {
            Codigo = Limpiar(dto.Codigo),
            FechaPedido = dto.FechaPedido ?? DateTime.UtcNow,
            FechaEntrega = dto.FechaEntrega,
            Estado = string.IsNullOrWhiteSpace(dto.Estado) ? "Pendiente" : dto.Estado.Trim(),
            Prioridad = Limpiar(dto.Prioridad),
            Total = dto.Total,
            Saldo = dto.Saldo,
            IdCliente = dto.IdCliente,
            IdSecretaria = dto.IdSecretaria,
            CreatedAt = DateTime.UtcNow
        };

        foreach (var item in dto.Detalles)
            pedido.Detalles.Add(CrearDetalle(item));

        _context.Pedidos.Add(pedido);
        await _context.SaveChangesAsync();
        await tx.CommitAsync();

        var resultado = await ObtenerPedidoCompleto(pedido.IdPedido);
        return CreatedAtAction(nameof(ObtenerPedidoPorId),
            new { idPedido = pedido.IdPedido }, resultado);
    }

    [HttpGet]
    public async Task<ActionResult<List<PedidoResponseDto>>> ObtenerPedidos()
    {
        var pedidos = await _context.Pedidos.AsNoTracking()
            .Include(p => p.Detalles)
            .Include(p => p.Historial)
            .OrderByDescending(p => p.FechaPedido)
            .ToListAsync();

        return Ok(pedidos.Select(Mapear).ToList());
    }

    [HttpGet("{idPedido:int}")]
    public async Task<ActionResult<PedidoResponseDto>> ObtenerPedidoPorId(int idPedido)
    {
        var pedido = await _context.Pedidos.AsNoTracking()
            .Include(p => p.Detalles)
            .Include(p => p.Historial)
            .FirstOrDefaultAsync(p => p.IdPedido == idPedido);

        if (pedido == null)
            return NotFound(new { mensaje = "No se encontró el pedido." });

        return Ok(Mapear(pedido));
    }

    [Authorize(Roles = "Administrador,Secretaria")]
    [HttpPatch("{idPedido:int}")]
    public async Task<ActionResult<PedidoResponseDto>> ModificarPedido(
        int idPedido, PedidoModifyDto dto)
    {
        var pedido = await _context.Pedidos
            .FirstOrDefaultAsync(p => p.IdPedido == idPedido);

        if (pedido == null)
            return NotFound(new { mensaje = "No se encontró el pedido." });

        if (dto.IdCliente.HasValue &&
            !await _context.Clientes.AnyAsync(c => c.IdCliente == dto.IdCliente && c.DeletedAt == null))
            return BadRequest(new { mensaje = "El cliente indicado no existe o está eliminado." });

        if (dto.IdSecretaria.HasValue &&
            !await _context.Secretarias.AnyAsync(s => s.UsuarioId == dto.IdSecretaria.Value))
            return BadRequest(new { mensaje = "La secretaria indicada no existe." });

        pedido.Codigo = dto.Codigo == null ? pedido.Codigo : Limpiar(dto.Codigo);
        pedido.FechaPedido = dto.FechaPedido ?? pedido.FechaPedido;
        pedido.FechaEntrega = dto.FechaEntrega ?? pedido.FechaEntrega;
        pedido.Prioridad = dto.Prioridad == null ? pedido.Prioridad : Limpiar(dto.Prioridad);
        pedido.Total = dto.Total ?? pedido.Total;
        pedido.Saldo = dto.Saldo ?? pedido.Saldo;
        pedido.IdCliente = dto.IdCliente ?? pedido.IdCliente;
        pedido.IdSecretaria = dto.IdSecretaria ?? pedido.IdSecretaria;
        pedido.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return Ok(await ObtenerPedidoCompleto(idPedido));
    }

    [Authorize(Roles = "Administrador")]
    [HttpDelete("{idPedido:int}")]
    public async Task<IActionResult> EliminarPedido(int idPedido)
    {
        var pedido = await _context.Pedidos
            .Include(p => p.Detalles)
            .Include(p => p.Historial)
            .FirstOrDefaultAsync(p => p.IdPedido == idPedido);

        if (pedido == null)
            return NotFound(new { mensaje = "No se encontró el pedido." });

        var tieneDependencias = await _context.Proformas.AnyAsync(x => x.IdPedido == idPedido)
            || await _context.Pagos.AnyAsync(x => x.IdPedido == idPedido)
            || await _context.ArchivosAdjuntos.AnyAsync(x => x.IdPedido == idPedido)
            || await _context.Disenos.AnyAsync(x => x.IdPedido == idPedido)
            || await _context.OrdenesTrabajo.AnyAsync(x => x.IdPedido == idPedido)
            || await _context.Alertas.AnyAsync(x => x.IdPedido == idPedido)
            || await _context.NotificacionesInternas.AnyAsync(x => x.IdPedido == idPedido)
            || await _context.EnviosComunicacion.AnyAsync(x => x.IdPedido == idPedido);

        if (tieneDependencias)
            return Conflict(new { mensaje = "No se puede eliminar el pedido porque tiene registros asociados en otros módulos." });

        _context.DetallesPedido.RemoveRange(pedido.Detalles);
        _context.HistorialesEstadoPedido.RemoveRange(pedido.Historial);
        _context.Pedidos.Remove(pedido);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("{idPedido:int}/detalles")]
    public async Task<ActionResult<List<DetallePedidoResponseDto>>> ObtenerDetalles(int idPedido)
    {
        if (!await _context.Pedidos.AnyAsync(p => p.IdPedido == idPedido))
            return NotFound(new { mensaje = "No se encontró el pedido." });

        var detalles = await _context.DetallesPedido.AsNoTracking()
            .Where(d => d.IdPedido == idPedido)
            .OrderBy(d => d.IdDetalle)
            .ToListAsync();

        return Ok(detalles.Select(MapearDetalle).ToList());
    }
    [Authorize(Roles = "Administrador,Secretaria")]
    [HttpPost("{idPedido:int}/detalles")]
    public async Task<ActionResult<DetallePedidoResponseDto>> AgregarDetalle(
        int idPedido, DetallePedidoItemDto dto)
    {
        if (!await _context.Pedidos.AnyAsync(p => p.IdPedido == idPedido))
            return NotFound(new { mensaje = "No se encontró el pedido." });

        if (dto.IdTipoTrabajo.HasValue &&
            !await _context.TiposTrabajo.AnyAsync(t => t.IdTipoTrabajo == dto.IdTipoTrabajo))
            return BadRequest(new { mensaje = "El tipo de trabajo indicado no existe." });

        var detalle = CrearDetalle(dto);
        detalle.IdPedido = idPedido;
        detalle.CreatedAt = DateTime.UtcNow;
        _context.DetallesPedido.Add(detalle);
        await _context.SaveChangesAsync();

        return Ok(MapearDetalle(detalle));
    }
    [Authorize(Roles = "Administrador,Secretaria")]
    [HttpPatch("{idPedido:int}/detalles/{idDetalle:int}")]
    public async Task<ActionResult<DetallePedidoResponseDto>> ModificarDetalle(
        int idPedido, int idDetalle, DetallePedidoModifyDto dto)
    {
        var detalle = await _context.DetallesPedido
            .FirstOrDefaultAsync(d => d.IdDetalle == idDetalle && d.IdPedido == idPedido);

        if (detalle == null)
            return NotFound(new { mensaje = "No se encontró el detalle dentro del pedido indicado." });

        if (dto.IdTipoTrabajo.HasValue &&
            !await _context.TiposTrabajo.AnyAsync(t => t.IdTipoTrabajo == dto.IdTipoTrabajo))
            return BadRequest(new { mensaje = "El tipo de trabajo indicado no existe." });

        detalle.Descripcion = dto.Descripcion ?? detalle.Descripcion;
        detalle.Cantidad = dto.Cantidad ?? detalle.Cantidad;
        detalle.Ancho = dto.Ancho ?? detalle.Ancho;
        detalle.Alto = dto.Alto ?? detalle.Alto;
        detalle.Profundidad = dto.Profundidad ?? detalle.Profundidad;
        detalle.UnidadMedida = dto.UnidadMedida ?? detalle.UnidadMedida;
        detalle.PrecioUnitario = dto.PrecioUnitario ?? detalle.PrecioUnitario;
        detalle.MedidaCalculada = dto.MedidaCalculada ?? detalle.MedidaCalculada;
        detalle.Subtotal = dto.Subtotal ?? detalle.Subtotal;
        detalle.IdTipoTrabajo = dto.IdTipoTrabajo ?? detalle.IdTipoTrabajo;
        detalle.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return Ok(MapearDetalle(detalle));
    }
    [Authorize(Roles = "Administrador,Secretaria")]
    [HttpDelete("{idPedido:int}/detalles/{idDetalle:int}")]
    public async Task<IActionResult> EliminarDetalle(int idPedido, int idDetalle)
    {
        var detalle = await _context.DetallesPedido
            .FirstOrDefaultAsync(d => d.IdDetalle == idDetalle && d.IdPedido == idPedido);

        if (detalle == null)
            return NotFound(new { mensaje = "No se encontró el detalle dentro del pedido indicado." });

        _context.DetallesPedido.Remove(detalle);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("{idPedido:int}/historial")]
    public async Task<ActionResult<List<HistorialEstadoPedidoResponseDto>>> ObtenerHistorial(int idPedido)
    {
        if (!await _context.Pedidos.AnyAsync(p => p.IdPedido == idPedido))
            return NotFound(new { mensaje = "No se encontró el pedido." });

        var historial = await _context.HistorialesEstadoPedido.AsNoTracking()
            .Where(h => h.IdPedido == idPedido)
            .OrderByDescending(h => h.FechaCambio)
            .ToListAsync();

        return Ok(historial.Select(MapearHistorial).ToList());
    }

    [HttpPatch("{idPedido:int}/estado")]
    public async Task<ActionResult<HistorialEstadoPedidoResponseDto>> CambiarEstado(
        int idPedido, PedidoCambiarEstadoDto dto)
    {
        var pedido = await _context.Pedidos
            .FirstOrDefaultAsync(p => p.IdPedido == idPedido);

        if (pedido == null)
            return NotFound(new { mensaje = "No se encontró el pedido." });

        if (!await _context.Usuarios.AnyAsync(u => u.UsuarioId == dto.IdUsuario))
            return BadRequest(new { mensaje = "El usuario indicado no existe." });

        var nuevoEstado = dto.EstadoNuevo.Trim();
        if (string.IsNullOrWhiteSpace(nuevoEstado))
            return BadRequest(new { mensaje = "El nuevo estado es obligatorio." });

        var anterior = pedido.Estado;
        await using var tx = await _context.Database.BeginTransactionAsync();

        pedido.Estado = nuevoEstado;
        pedido.UpdatedAt = DateTime.UtcNow;

        var registro = new HistorialEstadoPedido
        {
            IdPedido = idPedido,
            IdUsuario = dto.IdUsuario,
            EstadoAnterior = anterior,
            EstadoNuevo = nuevoEstado,
            FechaCambio = DateTime.UtcNow,
            Observacion = Limpiar(dto.Observacion),
            CreatedAt = DateTime.UtcNow
        };

        _context.HistorialesEstadoPedido.Add(registro);
        await _context.SaveChangesAsync();
        await tx.CommitAsync();

        return Ok(MapearHistorial(registro));
    }

    private async Task<PedidoResponseDto?> ObtenerPedidoCompleto(int idPedido)
    {
        var pedido = await _context.Pedidos.AsNoTracking()
            .Include(p => p.Detalles)
            .Include(p => p.Historial)
            .FirstOrDefaultAsync(p => p.IdPedido == idPedido);

        return pedido == null ? null : Mapear(pedido);
    }

    private static PedidoResponseDto Mapear(Pedido p) => new(
        p.IdPedido, p.Codigo, p.FechaPedido, p.FechaEntrega, p.Estado,
        p.Prioridad, p.Total, p.Saldo, p.DiasRestantes, p.IdCliente, p.IdSecretaria,
        p.Detalles.Select(MapearDetalle).ToList(),
        p.Historial.OrderByDescending(h => h.FechaCambio).Select(MapearHistorial).ToList()
    );

    private static DetallePedidoResponseDto MapearDetalle(DetallePedido d) => new(
        d.IdDetalle, d.Descripcion, d.Cantidad, d.Ancho, d.Alto, d.Profundidad,
        d.UnidadMedida, d.PrecioUnitario, d.MedidaCalculada, d.Subtotal, d.IdTipoTrabajo
    );

    private static HistorialEstadoPedidoResponseDto MapearHistorial(HistorialEstadoPedido h) => new(
        h.IdHistorial, h.IdPedido, h.IdUsuario, h.EstadoAnterior,
        h.EstadoNuevo, h.FechaCambio, h.Observacion
    );

    private static DetallePedido CrearDetalle(DetallePedidoItemDto d) => new()
    {
        Descripcion = Limpiar(d.Descripcion),
        Cantidad = d.Cantidad,
        Ancho = d.Ancho,
        Alto = d.Alto,
        Profundidad = d.Profundidad,
        UnidadMedida = Limpiar(d.UnidadMedida),
        PrecioUnitario = d.PrecioUnitario,
        MedidaCalculada = d.MedidaCalculada,
        Subtotal = d.Subtotal,
        IdTipoTrabajo = d.IdTipoTrabajo,
        CreatedAt = DateTime.UtcNow
    };

    private static string? Limpiar(string? valor) =>
        string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
}
