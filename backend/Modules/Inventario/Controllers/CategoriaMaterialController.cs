using backend.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Modules;
[Authorize]
[Route("api/[controller]")]
[ApiController]
public class CategoriaMaterialController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public CategoriaMaterialController(ApplicationDbContext context)
    {
        _context = context;
    }
    [Authorize(Roles = "Administrador")]
    [HttpPost]
    public async Task<ActionResult<CategoriaMaterialResponseDto>> CrearCategoria(
        CategoriaMaterialCreateDto dto)
    {
        var nombre = dto.Nombre.Trim();

        var existe = await _context.CategoriasMaterial
            .AnyAsync(c => c.Nombre.ToLower() == nombre.ToLower());

        if (existe)
            return Conflict(new { mensaje = "Ya existe una categoría con ese nombre." });

        var categoria = new CategoriaMaterial
        {
            Nombre = nombre,
            Descripcion = Limpiar(dto.Descripcion),
            Estado = dto.Estado,
            CreatedAt = DateTime.UtcNow
        };

        _context.CategoriasMaterial.Add(categoria);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(ObtenerCategoriaPorId),
            new { idCategoria = categoria.IdCategoria },
            Mapear(categoria));
    }

    [HttpGet]
    public async Task<ActionResult<List<CategoriaMaterialResponseDto>>> ObtenerCategorias()
    {
        var categorias = await _context.CategoriasMaterial
            .AsNoTracking()
            .Where(c => c.DeletedAt == null)
            .OrderBy(c => c.Nombre)
            .ToListAsync();

        return Ok(categorias.Select(Mapear).ToList());
    }

    [HttpGet("{idCategoria:int}")]
    public async Task<ActionResult<CategoriaMaterialResponseDto>> ObtenerCategoriaPorId(
        int idCategoria)
    {
        var categoria = await _context.CategoriasMaterial
            .AsNoTracking()
            .FirstOrDefaultAsync(c =>
                c.IdCategoria == idCategoria &&
                c.DeletedAt == null);

        if (categoria == null)
            return NotFound(new { mensaje = "No se encontró la categoría." });

        return Ok(Mapear(categoria));
    }
    [Authorize(Roles = "Administrador")]
    [HttpPut("{idCategoria:int}")]
    public async Task<ActionResult<CategoriaMaterialResponseDto>> ModificarCategoria(
        int idCategoria, CategoriaMaterialModifyDto dto)
    {
        var categoria = await _context.CategoriasMaterial
            .FirstOrDefaultAsync(c =>
                c.IdCategoria == idCategoria &&
                c.DeletedAt == null);

        if (categoria == null)
            return NotFound(new { mensaje = "No se encontró la categoría." });

        var nombre = dto.Nombre.Trim();

        var existe = await _context.CategoriasMaterial
            .AnyAsync(c =>
                c.IdCategoria != idCategoria &&
                c.Nombre.ToLower() == nombre.ToLower());

        if (existe)
            return Conflict(new { mensaje = "Ya existe otra categoría con ese nombre." });

        categoria.Nombre = nombre;
        categoria.Descripcion = Limpiar(dto.Descripcion);
        categoria.Estado = dto.Estado;
        categoria.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(Mapear(categoria));
    }
    
    
    
    

    [Authorize(Roles = "Administrador")]
    [HttpDelete("{idCategoria:int}")]
    public async Task<IActionResult> EliminarCategoria(int idCategoria)
    {
        var categoria = await _context.CategoriasMaterial
            .FirstOrDefaultAsync(c =>
                c.IdCategoria == idCategoria &&
                c.DeletedAt == null);

        if (categoria == null)
            return NotFound(new { mensaje = "No se encontró la categoría." });

        var tieneMateriales = await _context.Materiales
            .AnyAsync(m =>
                m.IdCategoria == idCategoria &&
                m.DeletedAt == null);

        if (tieneMateriales)
            return Conflict(new
            {
                mensaje = "No se puede eliminar la categoría porque tiene materiales asociados."
            });

        categoria.DeletedAt = DateTime.UtcNow;
        categoria.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static CategoriaMaterialResponseDto Mapear(CategoriaMaterial c) => new(
        c.IdCategoria,
        c.Nombre,
        c.Descripcion,
        c.Estado,
        c.CreatedAt,
        c.UpdatedAt
    );

    private static string? Limpiar(string? valor) =>
        string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
}
