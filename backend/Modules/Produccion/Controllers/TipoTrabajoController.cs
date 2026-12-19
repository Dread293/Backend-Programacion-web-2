using backend.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace backend.Modules;


[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TipoTrabajoController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public TipoTrabajoController(ApplicationDbContext context) => _context=context;
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TipoTrabajoResponseDto>>> ObtenerTiposTrabajo([FromQuery] bool incluirInactivos=false)
    {
        var q=_context.TiposTrabajo.AsNoTracking(); if (!incluirInactivos) q=q.Where(x=>x.DeletedAt==null);
        return Ok((await q.OrderBy(x=>x.Nombre).ToListAsync()).Select(Mapear));
    }
    [HttpGet("{id:int}")]
    public async Task<ActionResult<TipoTrabajoResponseDto>> ObtenerTipoTrabajo(int id)
    {
        var x=await _context.TiposTrabajo.AsNoTracking().FirstOrDefaultAsync(x=>x.IdTipoTrabajo==id && x.DeletedAt==null);
        return x is null ? NotFound(new { mensaje="Tipo de trabajo no encontrado." }) : Ok(Mapear(x));
    }
    [Authorize(Roles = "Administrador")]
    [HttpPost]
    public async Task<ActionResult<TipoTrabajoResponseDto>> CrearTipoTrabajo(TipoTrabajoCreateDto dto)
    {
        var nombre=dto.Nombre.Trim(); if (await _context.TiposTrabajo.AnyAsync(x=>x.DeletedAt==null && x.Nombre!.ToLower()==nombre.ToLower())) return Conflict(new { mensaje="Ya existe un tipo de trabajo activo con ese nombre." });
        var x=new TipoTrabajo { Nombre=nombre, UnidadMedida=dto.UnidadMedida, PrecioBase=dto.PrecioBase, Estado=dto.Estado ?? "Activo", CreatedAt=DateTime.UtcNow, UpdatedAt=DateTime.UtcNow };
        _context.TiposTrabajo.Add(x); await _context.SaveChangesAsync(); return CreatedAtAction(nameof(ObtenerTipoTrabajo),new { id=x.IdTipoTrabajo },Mapear(x));
    }
    [Authorize(Roles = "Administrador")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<TipoTrabajoResponseDto>> ActualizarTipoTrabajo(int id, TipoTrabajoUpdateDto dto)
    {
        var x=await _context.TiposTrabajo.FirstOrDefaultAsync(x=>x.IdTipoTrabajo==id && x.DeletedAt==null);
        if (x is null) return NotFound(new { mensaje="Tipo de trabajo no encontrado." });
        var nombre=dto.Nombre.Trim(); if (await _context.TiposTrabajo.AnyAsync(y=>y.IdTipoTrabajo!=id && y.DeletedAt==null && y.Nombre!.ToLower()==nombre.ToLower())) return Conflict(new { mensaje="Ya existe otro tipo de trabajo activo con ese nombre." });
        x.Nombre=nombre; x.UnidadMedida=dto.UnidadMedida; x.PrecioBase=dto.PrecioBase; x.Estado=dto.Estado ?? x.Estado; x.UpdatedAt=DateTime.UtcNow;
        await _context.SaveChangesAsync(); return Ok(Mapear(x));
    }
    [Authorize(Roles = "Administrador")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> EliminarTipoTrabajo(int id)
    {
        var x=await _context.TiposTrabajo.FirstOrDefaultAsync(x=>x.IdTipoTrabajo==id && x.DeletedAt==null);
        if (x is null) return NotFound(new { mensaje="Tipo de trabajo no encontrado." });
        var tieneDetalles = await _context.DetallesPedido.AnyAsync(d=>d.IdTipoTrabajo==id);
        x.DeletedAt=DateTime.UtcNow; x.UpdatedAt=DateTime.UtcNow; x.Estado="Inactivo";
        await _context.SaveChangesAsync();
        return Ok(new { mensaje = tieneDetalles ? "Tipo de trabajo desactivado; se conservan sus detalles históricos." : "Tipo de trabajo eliminado lógicamente." });
    }
    private static TipoTrabajoResponseDto Mapear(TipoTrabajo x)=>new(){IdTipoTrabajo=x.IdTipoTrabajo,Nombre=x.Nombre,UnidadMedida=x.UnidadMedida,PrecioBase=x.PrecioBase,Estado=x.Estado,CreatedAt=x.CreatedAt,UpdatedAt=x.UpdatedAt};
}
