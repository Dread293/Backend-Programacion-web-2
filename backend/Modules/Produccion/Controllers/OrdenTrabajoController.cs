using backend.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace backend.Modules;
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class OrdenTrabajoController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public OrdenTrabajoController(ApplicationDbContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrdenTrabajoResponseDto>>> ObtenerOrdenes([FromQuery] int? idPedido, [FromQuery] int? idUsuarioEjecuta, [FromQuery] string? estado)
    {
        var q = _context.OrdenesTrabajo.AsNoTracking().Include(x => x.Ejecutor).ThenInclude(x => x!.Usuario).AsQueryable();
        if (idPedido.HasValue) q = q.Where(x => x.IdPedido == idPedido);
        if (idUsuarioEjecuta.HasValue) q = q.Where(x => x.IdUsuarioEjecuta == idUsuarioEjecuta);
        if (!string.IsNullOrWhiteSpace(estado)) q = q.Where(x => x.Estado == estado);
        return Ok((await q.OrderByDescending(x => x.CreatedAt).ToListAsync()).Select(Mapear));
    }
    [HttpGet("{idTarea:int}")]
    public async Task<ActionResult<OrdenTrabajoResponseDto>> ObtenerOrdenPorId(int idTarea)
    {
        var x = await _context.OrdenesTrabajo.AsNoTracking().Include(x => x.Ejecutor).ThenInclude(x => x!.Usuario).FirstOrDefaultAsync(x => x.IdTarea == idTarea);
        return x is null ? NotFound(new { mensaje = "Orden de trabajo no encontrada." }) : Ok(Mapear(x));
    }

    [Authorize(Roles = "Administrador,Secretaria")]
    [HttpPost]
    public async Task<ActionResult<OrdenTrabajoResponseDto>> CrearOrden(OrdenTrabajoCreateDto dto)
    {
        var error = await ValidarReferencias(dto.IdPedido, dto.IdUsuarioAsigna, dto.IdUsuarioEjecuta);
        if (error != null) return BadRequest(new { mensaje = error });
        if (dto.FechaFin.HasValue && dto.FechaAsignacion.HasValue && dto.FechaFin < dto.FechaAsignacion) return BadRequest(new { mensaje = "La fecha de fin no puede ser anterior a la asignación." });
        var item = new OrdenTrabajo { TipoTarea=dto.TipoTarea, Estado=dto.Estado ?? "Pendiente", FechaAsignacion=dto.FechaAsignacion ?? DateTime.UtcNow,
            FechaFin=dto.FechaFin, AvancePct=dto.AvancePct ?? 0, IdPedido=dto.IdPedido, IdUsuarioAsigna=dto.IdUsuarioAsigna,
            IdUsuarioEjecuta=dto.IdUsuarioEjecuta, CreatedAt=DateTime.UtcNow, UpdatedAt=DateTime.UtcNow };
        _context.OrdenesTrabajo.Add(item); await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(ObtenerOrdenPorId), new { idTarea=item.IdTarea }, Mapear(item));
    }
    [Authorize(Roles = "Administrador,Secretaria")]
    [HttpPatch("{idTarea:int}")]
    public async Task<ActionResult<OrdenTrabajoResponseDto>> ActualizarOrden(int idTarea, OrdenTrabajoUpdateDto dto)
    {
        var item = await _context.OrdenesTrabajo.FirstOrDefaultAsync(x => x.IdTarea == idTarea);
        if (item is null) return NotFound(new { mensaje = "Orden de trabajo no encontrada." });
        var error = await ValidarReferencias(dto.IdPedido, dto.IdUsuarioAsigna, dto.IdUsuarioEjecuta);
        if (error != null) return BadRequest(new { mensaje = error });
        if (dto.AvancePct is < 0 or > 100) return BadRequest(new { mensaje = "El avance debe estar entre 0 y 100." });
        if (dto.FechaFin.HasValue && dto.FechaAsignacion.HasValue && dto.FechaFin < dto.FechaAsignacion) return BadRequest(new { mensaje = "La fecha de fin no puede ser anterior a la asignación." });
        item.TipoTarea=dto.TipoTarea; item.Estado=dto.Estado; item.FechaAsignacion=dto.FechaAsignacion; item.FechaFin=dto.FechaFin;
        item.AvancePct=dto.AvancePct; item.IdPedido=dto.IdPedido; item.IdUsuarioAsigna=dto.IdUsuarioAsigna; item.IdUsuarioEjecuta=dto.IdUsuarioEjecuta;
        item.UpdatedAt=DateTime.UtcNow; await _context.SaveChangesAsync();
        return Ok(Mapear(await _context.OrdenesTrabajo.AsNoTracking().Include(x => x.Ejecutor).ThenInclude(x => x!.Usuario).FirstAsync(x => x.IdTarea == idTarea)));
    }
    [Authorize(Roles = "Administrador")]
    [HttpPatch("{idTarea:int}/asignar-ejecutor/{idUsuario:int}")]
    public async Task<IActionResult> AsignarEjecutor(int idTarea, int idUsuario)
    {
        var item = await _context.OrdenesTrabajo.FirstOrDefaultAsync(x => x.IdTarea == idTarea);
        if (item is null) return NotFound(new { mensaje = "Orden de trabajo no encontrada." });
        if (!await _context.PersonalesTaller.AnyAsync(x => x.UsuarioId == idUsuario)) return BadRequest(new { mensaje = "El usuario indicado no pertenece al personal de taller." });
        item.IdUsuarioEjecuta=idUsuario; item.UpdatedAt=DateTime.UtcNow; await _context.SaveChangesAsync();
        return Ok(new { mensaje = "Ejecutor asignado correctamente.", idTarea, idUsuarioEjecuta=idUsuario });
    }

    [Authorize(Roles = "Administrador,PersonalTaller")]

    [HttpPatch("{idTarea:int}/avance")]
    public async Task<IActionResult> ActualizarAvance(int idTarea, ActualizarAvanceOrdenDto dto)
    {
        var item = await _context.OrdenesTrabajo.FirstOrDefaultAsync(x => x.IdTarea == idTarea);
        if (item is null) return NotFound(new { mensaje = "Orden de trabajo no encontrada." });
        item.AvancePct=dto.AvancePct; if (!string.IsNullOrWhiteSpace(dto.Estado)) item.Estado=dto.Estado;
        if (dto.FechaFin.HasValue) item.FechaFin=dto.FechaFin;
        if (item.AvancePct >= 100 && string.IsNullOrWhiteSpace(dto.Estado)) { item.Estado="Completada"; item.FechaFin ??= DateTime.UtcNow; }
        item.UpdatedAt=DateTime.UtcNow; await _context.SaveChangesAsync();
        return Ok(new { mensaje="Avance actualizado correctamente.", idTarea=item.IdTarea, avancePct=item.AvancePct, estado=item.Estado, fechaFin=item.FechaFin });
    }

    [Authorize(Roles = "Administrador")]
    [HttpDelete("{idTarea:int}")]
    public async Task<IActionResult> EliminarOrden(int idTarea)
    {
        var item = await _context.OrdenesTrabajo.FirstOrDefaultAsync(x => x.IdTarea == idTarea);
        if (item is null) return NotFound(new { mensaje = "Orden de trabajo no encontrada." });
        if (await _context.MovimientosInventario.AnyAsync(x => x.IdTarea == idTarea)) return Conflict(new { mensaje = "No se puede eliminar: la orden tiene movimientos de inventario asociados." });
        _context.OrdenesTrabajo.Remove(item); await _context.SaveChangesAsync(); return NoContent();
    }
    private async Task<string?> ValidarReferencias(int? pedido, int? asigna, int? ejecuta)
    {
        if (pedido.HasValue && !await _context.Pedidos.AnyAsync(x => x.IdPedido == pedido)) return "El pedido indicado no existe.";
        if (asigna.HasValue && !await _context.Administradores.AnyAsync(x => x.UsuarioId == asigna)) return "El usuario asignador no está registrado como administrador.";
        if (ejecuta.HasValue && !await _context.PersonalesTaller.AnyAsync(x => x.UsuarioId == ejecuta)) return "El usuario ejecutor no pertenece al personal de taller.";
        return null;
    }
    private static OrdenTrabajoResponseDto Mapear(OrdenTrabajo x) => new() { IdTarea=x.IdTarea, TipoTarea=x.TipoTarea, Estado=x.Estado,
        FechaAsignacion=x.FechaAsignacion, FechaFin=x.FechaFin, AvancePct=x.AvancePct, IdPedido=x.IdPedido,
        IdUsuarioAsigna=x.IdUsuarioAsigna, IdUsuarioEjecuta=x.IdUsuarioEjecuta, NombreEjecutor=x.Ejecutor?.Usuario?.Nombre,
        CreatedAt=x.CreatedAt, UpdatedAt=x.UpdatedAt };
}
