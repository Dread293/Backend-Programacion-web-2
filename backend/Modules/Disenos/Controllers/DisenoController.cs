using backend.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Modules;
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class DisenoController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _environment;
    private const long MaxFileSize = 15 * 1024 * 1024;
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        { ".pdf", ".png", ".jpg", ".jpeg", ".webp", ".svg", ".ai", ".psd", ".cdr", ".zip" };

    public DisenoController(ApplicationDbContext context, IWebHostEnvironment environment)
    { _context = context; _environment = environment; }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DisenoResponseDto>>> ObtenerDisenos()
    {
        var items = await _context.Disenos.AsNoTracking()
            .Include(x => x.Disenador).ThenInclude(x => x!.Usuario)
            .Include(x => x.Archivos)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
        return Ok(items.Select(Mapear));
    }

    [HttpGet("{idDiseno:int}")]
    public async Task<ActionResult<DisenoResponseDto>> ObtenerDisenoPorId(int idDiseno)
    {
        var item = await _context.Disenos.AsNoTracking()
            .Include(x => x.Disenador).ThenInclude(x => x!.Usuario)
            .Include(x => x.Archivos)
            .FirstOrDefaultAsync(x => x.IdDiseno == idDiseno);
        return item is null ? NotFound(new { mensaje = "Diseño no encontrado." }) : Ok(Mapear(item));
    }
    [Authorize(Roles = "Administrador,Disenador")]
    [HttpPost]
    public async Task<ActionResult<DisenoResponseDto>> CrearDiseno(DisenoCreateDto dto)
    {
        if (dto.IdPedido.HasValue && !await _context.Pedidos.AnyAsync(x => x.IdPedido == dto.IdPedido))
            return BadRequest(new { mensaje = "El pedido indicado no existe." });
        if (dto.IdUsuarioDisenador.HasValue && !await _context.Disenadores.AnyAsync(x => x.UsuarioId == dto.IdUsuarioDisenador))
            return BadRequest(new { mensaje = "El usuario indicado no está registrado como diseñador." });
        if (dto.FechaAprobacion.HasValue && dto.FechaInicio.HasValue && dto.FechaAprobacion < dto.FechaInicio)
            return BadRequest(new { mensaje = "La fecha de aprobación no puede ser anterior a la fecha de inicio." });

        var item = new Diseno { Version = dto.Version ?? 1, Estado = dto.Estado ?? "Pendiente",
            FechaInicio = dto.FechaInicio, FechaAprobacion = dto.FechaAprobacion, Observaciones = dto.Observaciones,
            IdPedido = dto.IdPedido, IdUsuarioDisenador = dto.IdUsuarioDisenador,
            CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
        _context.Disenos.Add(item);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(ObtenerDisenoPorId), new { idDiseno = item.IdDiseno }, Mapear(item));
    }
    [Authorize(Roles = "Administrador,Disenador")]
    [HttpPatch("{idDiseno:int}")]
    public async Task<ActionResult<DisenoResponseDto>> ActualizarDiseno(int idDiseno, DisenoUpdateDto dto)
    {
        var item = await _context.Disenos.FirstOrDefaultAsync(x => x.IdDiseno == idDiseno);
        if (item is null) return NotFound(new { mensaje = "Diseño no encontrado." });
        if (dto.IdPedido.HasValue && !await _context.Pedidos.AnyAsync(x => x.IdPedido == dto.IdPedido)) return BadRequest(new { mensaje = "El pedido indicado no existe." });
        if (dto.IdUsuarioDisenador.HasValue && !await _context.Disenadores.AnyAsync(x => x.UsuarioId == dto.IdUsuarioDisenador)) return BadRequest(new { mensaje = "El usuario indicado no está registrado como diseñador." });
        if (dto.FechaAprobacion.HasValue && dto.FechaInicio.HasValue && dto.FechaAprobacion < dto.FechaInicio) return BadRequest(new { mensaje = "La fecha de aprobación no puede ser anterior a la fecha de inicio." });
        item.Version = dto.Version; item.Estado = dto.Estado; item.FechaInicio = dto.FechaInicio;
        item.FechaAprobacion = dto.FechaAprobacion; item.Observaciones = dto.Observaciones;
        item.IdPedido = dto.IdPedido; item.IdUsuarioDisenador = dto.IdUsuarioDisenador; item.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return Ok(Mapear(await _context.Disenos.AsNoTracking().Include(x => x.Disenador).ThenInclude(x => x!.Usuario).Include(x => x.Archivos).FirstAsync(x => x.IdDiseno == idDiseno)));
    }
    [Authorize(Roles = "Administrador,Secretaria")]

    [HttpPatch("{idDiseno:int}/asignar-disenador/{idUsuario:int}")]
    public async Task<IActionResult> AsignarDisenador(int idDiseno, int idUsuario)
    {
        var item = await _context.Disenos.FirstOrDefaultAsync(x => x.IdDiseno == idDiseno);
        if (item is null) return NotFound(new { mensaje = "Diseño no encontrado." });
        if (!await _context.Disenadores.AnyAsync(x => x.UsuarioId == idUsuario)) return BadRequest(new { mensaje = "El usuario no pertenece al grupo de diseñadores." });
        item.IdUsuarioDisenador = idUsuario; item.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return Ok(new { mensaje = "Diseñador asignado correctamente." });
    }


    [Authorize(Roles = "Administrador,Disenador")]
    // Recibe multipart/form-data: archivo (obligatorio), version (opcional), idPedido (opcional).
    [HttpPost("{idDiseno:int}/archivos")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(MaxFileSize)]
    public async Task<ActionResult<ArchivoAdjuntoResponseDto>> AdjuntarArchivo(int idDiseno, [FromForm] IFormFile archivo, [FromForm] int? version)
    {
        var diseno = await _context.Disenos.FirstOrDefaultAsync(x => x.IdDiseno == idDiseno);
        if (diseno is null) return NotFound(new { mensaje = "Diseño no encontrado." });
        if (archivo is null || archivo.Length == 0) return BadRequest(new { mensaje = "Debe seleccionar un archivo no vacío." });
        if (archivo.Length > MaxFileSize) return BadRequest(new { mensaje = "El archivo supera el límite de 15 MB." });
        var extension = Path.GetExtension(Path.GetFileName(archivo.FileName));
        if (!AllowedExtensions.Contains(extension)) return BadRequest(new { mensaje = "Extensión no permitida. Formatos: PDF, imágenes, AI, PSD, CDR y ZIP." });

        var folder = Path.Combine(_environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot"), "uploads", "disenos");
        Directory.CreateDirectory(folder);
        var storedName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var fullPath = Path.Combine(folder, storedName);
        await using (var stream = new FileStream(fullPath, FileMode.CreateNew)) await archivo.CopyToAsync(stream);
        var relativePath = $"/uploads/disenos/{storedName}";
        var entity = new ArchivoAdjunto { Nombre = Path.GetFileName(archivo.FileName), Tipo = archivo.ContentType,
            RutaArchivo = relativePath, Version = version ?? diseno.Version ?? 1, FechaCarga = DateTime.UtcNow,
            IdPedido = diseno.IdPedido, IdDiseno = idDiseno, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
        try { _context.ArchivosAdjuntos.Add(entity); await _context.SaveChangesAsync(); }
        catch { if (System.IO.File.Exists(fullPath)) System.IO.File.Delete(fullPath); throw; }
        return CreatedAtAction(nameof(ObtenerDisenoPorId), new { idDiseno }, MapearArchivo(entity));
    }

    [HttpGet("{idDiseno:int}/archivos")]
    public async Task<ActionResult<IEnumerable<ArchivoAdjuntoResponseDto>>> ObtenerArchivos(int idDiseno)
    {
        if (!await _context.Disenos.AnyAsync(x => x.IdDiseno == idDiseno)) return NotFound(new { mensaje = "Diseño no encontrado." });
        var archivos = await _context.ArchivosAdjuntos.AsNoTracking().Where(x => x.IdDiseno == idDiseno).OrderByDescending(x => x.FechaCarga).ToListAsync();
        return Ok(archivos.Select(MapearArchivo));
    }
    [Authorize(Roles = "Administrador")]
    [HttpDelete("{idDiseno:int}")]
    public async Task<IActionResult> EliminarDiseno(int idDiseno)
    {
        var item = await _context.Disenos.Include(x => x.Archivos).FirstOrDefaultAsync(x => x.IdDiseno == idDiseno);
        if (item is null) return NotFound(new { mensaje = "Diseño no encontrado." });
        if (item.Archivos.Count > 0) return Conflict(new { mensaje = "No se puede eliminar el diseño mientras tenga archivos adjuntos. Elimine o reasigne primero los archivos." });
        _context.Disenos.Remove(item); await _context.SaveChangesAsync(); return NoContent();
    }

    private static DisenoResponseDto Mapear(Diseno x) => new() { IdDiseno=x.IdDiseno, Version=x.Version, Estado=x.Estado,
        FechaInicio=x.FechaInicio, FechaAprobacion=x.FechaAprobacion, Observaciones=x.Observaciones, IdPedido=x.IdPedido,
        IdUsuarioDisenador=x.IdUsuarioDisenador, NombreDisenador=x.Disenador?.Usuario?.Nombre,
        CreatedAt=x.CreatedAt, UpdatedAt=x.UpdatedAt, Archivos=x.Archivos.Select(MapearArchivo).ToList() };
    private static ArchivoAdjuntoResponseDto MapearArchivo(ArchivoAdjunto x) => new() { IdArchivo=x.IdArchivo, Nombre=x.Nombre,
        Tipo=x.Tipo, RutaArchivo=x.RutaArchivo, Version=x.Version, FechaCarga=x.FechaCarga, IdPedido=x.IdPedido,
        IdDiseno=x.IdDiseno, CreatedAt=x.CreatedAt, UpdatedAt=x.UpdatedAt };
}
