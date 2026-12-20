
using System.Data;
using backend.Infrastructure.Data;
using backend.Infrastructure.WebSockets;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace backend.Modules;

[Authorize(Roles = "Administrador,PersonalTaller")]
[Route("api/[controller]")]
[ApiController]
public class MovimientoInventarioController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IHubContext<NotificacionHub> _hubContext;

    public MovimientoInventarioController(
        ApplicationDbContext context,
        IHubContext<NotificacionHub> hubContext)
    {
        _context = context;
        _hubContext = hubContext;
    }

    [HttpPost]
    public async Task<ActionResult<MovimientoInventarioResponseDto>> RegistrarMovimiento(
        MovimientoInventarioCreateDto dto)
    {
        var tipo = dto.Tipo.Trim();

        if (!tipo.Equals("Entrada", StringComparison.OrdinalIgnoreCase) &&
            !tipo.Equals("Salida", StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest(new
            {
                mensaje = "El tipo debe ser Entrada o Salida."
            });
        }

        tipo = tipo.Equals("Entrada", StringComparison.OrdinalIgnoreCase)
            ? "Entrada"
            : "Salida";

        var material = await _context.Materiales
            .FirstOrDefaultAsync(m =>
                m.IdMaterial == dto.IdMaterial &&
                m.DeletedAt == null);

        if (material == null)
            return NotFound(new { mensaje = "No se encontró el material." });

        var almacen = await _context.Almacenes
            .FirstOrDefaultAsync(a =>
                a.IdAlmacen == dto.IdAlmacen &&
                a.DeletedAt == null &&
                a.Estado);

        if (almacen == null)
            return NotFound(new
            {
                mensaje = "No se encontró el almacén o está inactivo."
            });

        await using var transaccion =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        try
        {
            var stock = await _context.StocksAlmacen
                .FirstOrDefaultAsync(s =>
                    s.IdMaterial == dto.IdMaterial &&
                    s.IdAlmacen == dto.IdAlmacen);

            if (stock == null)
            {
                if (tipo == "Salida")
                {
                    return BadRequest(new
                    {
                        mensaje = "No existe stock de este material en el almacén."
                    });
                }

                stock = new StockAlmacen
                {
                    IdMaterial = dto.IdMaterial,
                    IdAlmacen = dto.IdAlmacen,
                    Cantidad = 0m,
                    StockMinimo = material.StockMinimo ?? 0m,
                    CreatedAt = DateTime.UtcNow
                };

                _context.StocksAlmacen.Add(stock);
            }

            if (tipo == "Salida" && stock.Cantidad < dto.Cantidad)
            {
                return BadRequest(new
                {
                    mensaje = "Stock insuficiente. No se puede realizar la salida.",
                    stockDisponible = stock.Cantidad,
                    cantidadSolicitada = dto.Cantidad
                });
            }

            if (tipo == "Entrada")
                stock.Cantidad += dto.Cantidad;
            else
                stock.Cantidad -= dto.Cantidad;

            stock.UpdatedAt = DateTime.UtcNow;

            // Guardar el stock dentro de la transacción.
            await _context.SaveChangesAsync();

            // Actualizar el stock general sumando las existencias de todos los almacenes.
            material.StockActual = await _context.StocksAlmacen
                .Where(s => s.IdMaterial == dto.IdMaterial)
                .SumAsync(s => (decimal?)s.Cantidad) ?? 0m;

            material.UpdatedAt = DateTime.UtcNow;

            var movimiento = new MovimientoInventario
            {
                Tipo = tipo,
                Cantidad = dto.Cantidad,
                Fecha = DateTime.UtcNow,
                Motivo = string.IsNullOrWhiteSpace(dto.Motivo)
                    ? null
                    : dto.Motivo.Trim(),
                IdMaterial = dto.IdMaterial,
                IdAlmacen = dto.IdAlmacen,
                IdTarea = dto.IdTarea,
                IdUsuarioTaller = dto.IdUsuarioTaller
            };

            _context.MovimientosInventario.Add(movimiento);

            await _context.SaveChangesAsync();

            // Confirmar la transacción antes de notificar a los clientes.
            await transaccion.CommitAsync();

            // Notificar a todas las sesiones conectadas que el inventario cambió.
            try
            {
                Console.WriteLine("INVENTARIO: intentando enviar evento SignalR");

                await _hubContext.Clients.All.SendAsync("InventarioActualizado");

                Console.WriteLine("INVENTARIO: evento SignalR enviado correctamente");
            }
            catch
            {
                // Un fallo de SignalR no debe invalidar un movimiento
                // que ya fue guardado correctamente en la base de datos.
            }

            var respuesta = await _context.MovimientosInventario
                .AsNoTracking()
                .Where(m => m.IdMovimiento == movimiento.IdMovimiento)
                .Select(m => new MovimientoInventarioResponseDto(
                    m.IdMovimiento,
                    m.Tipo,
                    m.Cantidad,
                    m.Fecha,
                    m.Motivo,
                    m.IdMaterial,
                    m.Material != null ? m.Material.Nombre : null,
                    m.IdAlmacen,
                    m.Almacen != null ? m.Almacen.Nombre : null,
                    m.IdTarea,
                    m.IdUsuarioTaller
                ))
                .FirstAsync();

            return CreatedAtAction(
                nameof(ObtenerMovimientoPorId),
                new { idMovimiento = movimiento.IdMovimiento },
                respuesta);
        }
        catch (DbUpdateException)
        {
            await transaccion.RollbackAsync();

            return Conflict(new
            {
                mensaje = "No se pudo registrar el movimiento. Verifica que no exista un conflicto con el stock."
            });
        }
        catch (Exception)
        {
            await transaccion.RollbackAsync();
            throw;
        }
    }

    [HttpGet]
    public async Task<ActionResult<List<MovimientoInventarioResponseDto>>>
        ObtenerHistorial()
    {
        var movimientos = await _context.MovimientosInventario
            .AsNoTracking()
            .OrderByDescending(m => m.Fecha)
            .Select(m => new MovimientoInventarioResponseDto(
                m.IdMovimiento,
                m.Tipo,
                m.Cantidad,
                m.Fecha,
                m.Motivo,
                m.IdMaterial,
                m.Material != null ? m.Material.Nombre : null,
                m.IdAlmacen,
                m.Almacen != null ? m.Almacen.Nombre : null,
                m.IdTarea,
                m.IdUsuarioTaller
            ))
            .ToListAsync();

        return Ok(movimientos);
    }

    [HttpGet("{idMovimiento:int}")]
    public async Task<ActionResult<MovimientoInventarioResponseDto>>
        ObtenerMovimientoPorId(int idMovimiento)
    {
        var movimiento = await _context.MovimientosInventario
            .AsNoTracking()
            .Where(m => m.IdMovimiento == idMovimiento)
            .Select(m => new MovimientoInventarioResponseDto(
                m.IdMovimiento,
                m.Tipo,
                m.Cantidad,
                m.Fecha,
                m.Motivo,
                m.IdMaterial,
                m.Material != null ? m.Material.Nombre : null,
                m.IdAlmacen,
                m.Almacen != null ? m.Almacen.Nombre : null,
                m.IdTarea,
                m.IdUsuarioTaller
            ))
            .FirstOrDefaultAsync();

        if (movimiento == null)
            return NotFound(new
            {
                mensaje = "No se encontró el movimiento."
            });

        return Ok(movimiento);
    }
}
