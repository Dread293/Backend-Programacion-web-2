
using backend.Infrastructure.Data;
using backend.Infrastructure.WebSockets;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace backend.Modules;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class MaterialController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IHubContext<NotificacionHub> _hubContext;

    public MaterialController(
        ApplicationDbContext context,
        IHubContext<NotificacionHub> hubContext)
    {
        _context = context;
        _hubContext = hubContext;
    }

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    public async Task<ActionResult<MaterialResponseDto>> CrearMaterial(
        MaterialCreateDto dto)
    {
        var categoria = await _context.CategoriasMaterial
            .FirstOrDefaultAsync(c =>
                c.IdCategoria == dto.IdCategoria &&
                c.DeletedAt == null &&
                c.Estado);

        if (categoria == null)
            return BadRequest(new
            {
                mensaje = "La categoría no existe o está inactiva."
            });

        var material = new Material
        {
            Nombre = dto.Nombre!.Trim(),
            Descripcion = Limpiar(dto.Descripcion),
            Unidad = Limpiar(dto.Unidad),
            StockActual = 0m,
            StockMinimo = dto.StockMinimo ?? 0m,
            IdCategoria = dto.IdCategoria,
            CreatedAt = DateTime.UtcNow
        };

        _context.Materiales.Add(material);
        await _context.SaveChangesAsync();

        await NotificarInventarioActualizado();

        return CreatedAtAction(
            nameof(ObtenerMaterialPorId),
            new { idMaterial = material.IdMaterial },
            Mapear(material));
    }

    [HttpGet]
    public async Task<ActionResult<List<MaterialResponseDto>>> ObtenerMateriales()
    {
        var materiales = await _context.Materiales
            .AsNoTracking()
            .Where(m => m.DeletedAt == null)
            .OrderBy(m => m.Nombre)
            .ToListAsync();

        return Ok(materiales.Select(Mapear).ToList());
    }

    [HttpGet("{idMaterial:int}")]
    public async Task<ActionResult<MaterialResponseDto>> ObtenerMaterialPorId(
        int idMaterial)
    {
        var material = await _context.Materiales
            .AsNoTracking()
            .FirstOrDefaultAsync(m =>
                m.IdMaterial == idMaterial &&
                m.DeletedAt == null);

        if (material == null)
            return NotFound(new { mensaje = "No se encontró el material." });

        return Ok(Mapear(material));
    }

    [Authorize(Roles = "Administrador")]
    [HttpPut("{idMaterial:int}")]
    public async Task<ActionResult<MaterialResponseDto>> ModificarMaterial(
        int idMaterial, MaterialModifyDto dto)
    {
        var material = await _context.Materiales
            .FirstOrDefaultAsync(m =>
                m.IdMaterial == idMaterial &&
                m.DeletedAt == null);

        if (material == null)
            return NotFound(new { mensaje = "No se encontró el material." });

        var categoria = await _context.CategoriasMaterial
            .AnyAsync(c =>
                c.IdCategoria == dto.IdCategoria &&
                c.DeletedAt == null &&
                c.Estado);

        if (!categoria)
            return BadRequest(new
            {
                mensaje = "La categoría no existe o está inactiva."
            });

        material.Nombre = dto.Nombre!.Trim();
        material.Descripcion = Limpiar(dto.Descripcion);
        material.Unidad = Limpiar(dto.Unidad);
        material.StockMinimo = dto.StockMinimo ?? 0m;
        material.IdCategoria = dto.IdCategoria;
        material.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        await NotificarInventarioActualizado();

        return Ok(Mapear(material));
    }

    [Authorize(Roles = "Administrador")]
    [HttpDelete("{idMaterial:int}")]
    public async Task<IActionResult> EliminarMaterial(int idMaterial)
    {
        var material = await _context.Materiales
            .FirstOrDefaultAsync(m =>
                m.IdMaterial == idMaterial &&
                m.DeletedAt == null);

        if (material == null)
            return NotFound(new { mensaje = "No se encontró el material." });

        material.DeletedAt = DateTime.UtcNow;
        material.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        await NotificarInventarioActualizado();

        return NoContent();
    }

    private async Task NotificarInventarioActualizado()
    {
        try
        {
            await _hubContext.Clients.All.SendAsync("InventarioActualizado");
        }
        catch
        {
            // Un fallo de SignalR no debe invalidar un cambio
            // que ya fue guardado correctamente en la base de datos.
        }
    }

    private static MaterialResponseDto Mapear(Material m) => new(
        m.IdMaterial,
        m.Nombre,
        m.Descripcion,
        m.Unidad,
        m.StockActual,
        m.StockMinimo,
        m.IdCategoria,
        m.CreatedAt,
        m.UpdatedAt
    );

    private static string? Limpiar(string? valor) =>
        string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
}
