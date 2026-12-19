using backend.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Modules;
[Authorize]
[Route("api/[controller]")]
[ApiController]
public class AlmacenController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public AlmacenController(ApplicationDbContext context)
    {
        _context = context;
    }
    [Authorize(Roles = "Administrador")]
    [HttpPost]
    public async Task<ActionResult<AlmacenResponseDto>> CrearAlmacen(
        AlmacenCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre))
            return BadRequest(new { mensaje = "El nombre del almacén es obligatorio." });

        var almacen = new Almacen
        {
            Nombre = dto.Nombre.Trim(),
            Ubicacion = Limpiar(dto.Ubicacion),
            Responsable = Limpiar(dto.Responsable),
            Estado = dto.Estado,
            CreatedAt = DateTime.UtcNow
        };

        _context.Almacenes.Add(almacen);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(ObtenerAlmacenPorId),
            new { idAlmacen = almacen.IdAlmacen },
            Mapear(almacen));
    }

    [HttpGet]
    public async Task<ActionResult<List<AlmacenResponseDto>>> ObtenerAlmacenes()
    {
        var almacenes = await _context.Almacenes
            .AsNoTracking()
            .Where(a => a.DeletedAt == null)
            .OrderBy(a => a.Nombre)
            .ToListAsync();

        return Ok(almacenes.Select(Mapear).ToList());
    }

    [HttpGet("{idAlmacen:int}")]
    public async Task<ActionResult<AlmacenResponseDto>> ObtenerAlmacenPorId(
        int idAlmacen)
    {
        var almacen = await _context.Almacenes
            .AsNoTracking()
            .FirstOrDefaultAsync(a =>
                a.IdAlmacen == idAlmacen &&
                a.DeletedAt == null);

        if (almacen == null)
            return NotFound(new { mensaje = "No se encontró el almacén." });

        return Ok(Mapear(almacen));
    }
    [Authorize(Roles = "Administrador")]
    [HttpPut("{idAlmacen:int}")]
    public async Task<ActionResult<AlmacenResponseDto>> ModificarAlmacen(
        int idAlmacen, AlmacenModifyDto dto)
    {
        var almacen = await _context.Almacenes
            .FirstOrDefaultAsync(a =>
                a.IdAlmacen == idAlmacen &&
                a.DeletedAt == null);

        if (almacen == null)
            return NotFound(new { mensaje = "No se encontró el almacén." });

        if (string.IsNullOrWhiteSpace(dto.Nombre))
            return BadRequest(new { mensaje = "El nombre del almacén es obligatorio." });

        almacen.Nombre = dto.Nombre.Trim();
        almacen.Ubicacion = Limpiar(dto.Ubicacion);
        almacen.Responsable = Limpiar(dto.Responsable);
        almacen.Estado = dto.Estado;
        almacen.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(Mapear(almacen));
    }
    [Authorize(Roles = "Administrador")]
    [HttpDelete("{idAlmacen:int}")]
    public async Task<IActionResult> EliminarAlmacen(int idAlmacen)
    {
        var almacen = await _context.Almacenes
            .FirstOrDefaultAsync(a =>
                a.IdAlmacen == idAlmacen &&
                a.DeletedAt == null);

        if (almacen == null)
            return NotFound(new { mensaje = "No se encontró el almacén." });

        var tieneExistencias = await _context.StocksAlmacen
            .AnyAsync(s =>
                s.IdAlmacen == idAlmacen &&
                s.Cantidad > 0);

        if (tieneExistencias)
            return Conflict(new
            {
                mensaje = "No se puede eliminar el almacén porque todavía tiene materiales en existencia."
            });

        almacen.DeletedAt = DateTime.UtcNow;
        almacen.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return NoContent();
    }
    
    [HttpGet("{idAlmacen:int}/stock")]
    public async Task<ActionResult<List<StockAlmacenResponseDto>>> ObtenerStockAlmacen(
        int idAlmacen)
    {
        var almacenExiste = await _context.Almacenes
            .AnyAsync(a =>
                a.IdAlmacen == idAlmacen &&
                a.DeletedAt == null);

        if (!almacenExiste)
            return NotFound(new { mensaje = "No se encontró el almacén." });

        var stocks = await _context.StocksAlmacen
            .AsNoTracking()
            .Include(s => s.Material)
            .Where(s =>
                s.IdAlmacen == idAlmacen &&
                s.Material.DeletedAt == null)
            .OrderBy(s => s.Material.Nombre)
            .Select(s => new StockAlmacenResponseDto(
                s.IdStock,
                s.IdAlmacen,
                s.IdMaterial,
                s.Material.Nombre,
                s.Material.Unidad,
                s.Cantidad,
                s.StockMinimo
            ))
            .ToListAsync();

        return Ok(stocks);
    }

    private static AlmacenResponseDto Mapear(Almacen a) => new(
        a.IdAlmacen,
        a.Nombre,
        a.Ubicacion,
        a.Responsable,
        a.Estado,
        a.CreatedAt,
        a.UpdatedAt
    );

    private static string? Limpiar(string? valor) =>
        string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
}
