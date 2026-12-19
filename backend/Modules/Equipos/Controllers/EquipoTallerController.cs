using backend.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace backend.Modules;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class EquipoTallerController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public EquipoTallerController(ApplicationDbContext context)=>_context=context;
    [HttpGet]
    public async Task<ActionResult<IEnumerable<EquipoTallerResponseDto>>> ObtenerEquipos([FromQuery] bool incluirEliminados=false)
    {
        var q=_context.EquiposTaller.AsNoTracking().Include(x=>x.Responsable).ThenInclude(x=>x!.Usuario).AsQueryable();
        if(!incluirEliminados) q=q.Where(x=>x.DeletedAt==null);
        return Ok((await q.OrderBy(x=>x.Nombre).ToListAsync()).Select(Mapear));
    }
    [HttpGet("{idEquipo:int}")]
    public async Task<ActionResult<EquipoTallerResponseDto>> ObtenerEquipoPorId(int idEquipo)
    {
        var x=await _context.EquiposTaller.AsNoTracking().Include(x=>x.Responsable).ThenInclude(x=>x!.Usuario).FirstOrDefaultAsync(x=>x.IdEquipo==idEquipo && x.DeletedAt==null);
        return x is null?NotFound(new{mensaje="Equipo no encontrado."}):Ok(Mapear(x));
    }
    [Authorize(Roles = "Administrador")]
    [HttpPost]
    public async Task<ActionResult<EquipoTallerResponseDto>> CrearEquipo(EquipoTallerCreateDto dto)
    {
        var codigo=dto.Codigo.Trim();
        if(await _context.EquiposTaller.AnyAsync(x=>x.Codigo.ToLower()==codigo.ToLower())) return Conflict(new{mensaje="Ya existe un equipo con ese código."});
        if(dto.IdUsuarioResponsable.HasValue && !await _context.PersonalesTaller.AnyAsync(x=>x.UsuarioId==dto.IdUsuarioResponsable)) return BadRequest(new{mensaje="El responsable debe pertenecer al personal de taller."});
        var x=new EquipoTaller{Codigo=codigo,Nombre=dto.Nombre.Trim(),Marca=dto.Marca,FechaAdquisicion=dto.FechaAdquisicion,Estado=dto.Estado.Trim(),Descripcion=dto.Descripcion,IdUsuarioResponsable=dto.IdUsuarioResponsable,CreatedAt=DateTime.UtcNow,UpdatedAt=DateTime.UtcNow};
        _context.EquiposTaller.Add(x); await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(ObtenerEquipoPorId),new{idEquipo=x.IdEquipo},Mapear(await _context.EquiposTaller.AsNoTracking().Include(y=>y.Responsable).ThenInclude(y=>y!.Usuario).FirstAsync(y=>y.IdEquipo==x.IdEquipo)));
    }
    [Authorize(Roles = "Administrador")]
    [HttpPut("{idEquipo:int}")]
    public async Task<ActionResult<EquipoTallerResponseDto>> ActualizarEquipo(int idEquipo,EquipoTallerUpdateDto dto)
    {
        var x=await _context.EquiposTaller.FirstOrDefaultAsync(x=>x.IdEquipo==idEquipo && x.DeletedAt==null);
        if(x is null)return NotFound(new{mensaje="Equipo no encontrado."});
        var codigo=dto.Codigo.Trim(); if(await _context.EquiposTaller.AnyAsync(y=>y.IdEquipo!=idEquipo && y.Codigo.ToLower()==codigo.ToLower()))return Conflict(new{mensaje="Ya existe un equipo con ese código."});
        if(dto.IdUsuarioResponsable.HasValue && !await _context.PersonalesTaller.AnyAsync(y=>y.UsuarioId==dto.IdUsuarioResponsable))return BadRequest(new{mensaje="El responsable debe pertenecer al personal de taller."});
        x.Codigo=codigo;x.Nombre=dto.Nombre.Trim();x.Marca=dto.Marca;x.FechaAdquisicion=dto.FechaAdquisicion;x.Estado=dto.Estado.Trim();x.Descripcion=dto.Descripcion;x.IdUsuarioResponsable=dto.IdUsuarioResponsable;x.UpdatedAt=DateTime.UtcNow;
        await _context.SaveChangesAsync(); return Ok(Mapear(await _context.EquiposTaller.AsNoTracking().Include(y=>y.Responsable).ThenInclude(y=>y!.Usuario).FirstAsync(y=>y.IdEquipo==idEquipo)));
    }
    [Authorize(Roles = "Administrador")]
    [HttpPatch("{idEquipo:int}/responsable/{idUsuario:int}")]
    public async Task<IActionResult> AsignarResponsable(int idEquipo,int idUsuario)
    {
        var x=await _context.EquiposTaller.FirstOrDefaultAsync(x=>x.IdEquipo==idEquipo && x.DeletedAt==null);
        if(x is null)return NotFound(new{mensaje="Equipo no encontrado."});
        if(!await _context.PersonalesTaller.AnyAsync(y=>y.UsuarioId==idUsuario))return BadRequest(new{mensaje="El responsable debe pertenecer al personal de taller."});
        x.IdUsuarioResponsable=idUsuario;x.UpdatedAt=DateTime.UtcNow;await _context.SaveChangesAsync();return Ok(new{mensaje="Responsable asignado correctamente.",idEquipo,idUsuarioResponsable=idUsuario});
    }
    [Authorize(Roles = "Administrador")]
    [HttpDelete("{idEquipo:int}")]
    public async Task<IActionResult> EliminarEquipo(int idEquipo)
    {
        var x=await _context.EquiposTaller.FirstOrDefaultAsync(x=>x.IdEquipo==idEquipo && x.DeletedAt==null);
        if(x is null)return NotFound(new{mensaje="Equipo no encontrado."});
        x.DeletedAt=DateTime.UtcNow;x.UpdatedAt=DateTime.UtcNow;x.Estado="Inactivo";await _context.SaveChangesAsync();return NoContent();
    }
    private static EquipoTallerResponseDto Mapear(EquipoTaller x)=>new(){IdEquipo=x.IdEquipo,Codigo=x.Codigo,Nombre=x.Nombre,Marca=x.Marca,FechaAdquisicion=x.FechaAdquisicion,Estado=x.Estado,Descripcion=x.Descripcion,IdUsuarioResponsable=x.IdUsuarioResponsable,NombreResponsable=x.Responsable?.Usuario?.Nombre,CreatedAt=x.CreatedAt,UpdatedAt=x.UpdatedAt};
}
