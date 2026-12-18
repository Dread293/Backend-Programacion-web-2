using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace backend.Modules;
[Authorize]
[Route("api/[controller]")]
[ApiController]
public class EnvioComunicacionController : ControllerBase
{
    private int? ObtenerUsuarioId()
    {
        var usuarioId = User.FindFirstValue("sub");

        if (int.TryParse(usuarioId, out var id))
            return id;

        return null;
    }
    private readonly EnvioComunicacionService _envioService;

    public EnvioComunicacionController(
        EnvioComunicacionService envioService)
    {
        _envioService = envioService;
    }

    // POST: api/EnvioComunicacion
    [HttpPost]
    public async Task<IActionResult> CrearEnvio(
        [FromBody] EnvioComunicacionCreateDto dto)
    {
        var usuarioId = ObtenerUsuarioId();

        if (usuarioId == null)
            return Unauthorized(new { mensaje = "No se pudo identificar al usuario." });

        // Solo el administrador puede enviar comunicaciones generales.
       if (string.Equals(
            dto.TipoAlcance,
            "GENERAL",
            StringComparison.OrdinalIgnoreCase) &&
            !User.IsInRole("Administrador"))
        {
            return Forbid();
        }

        try
        {
            var resultado = await _envioService.CrearEnvioAsync(
                dto,
                usuarioId.Value
            );

            return CreatedAtAction(
                nameof(ObtenerEnvioPorId),
                new { id = resultado.IdEnvio },
                resultado
            );
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
        catch (Exception)
        {
            return StatusCode(500, new
            {
                mensaje = "Ocurrió un error interno al crear la comunicación."
            });
        }
            }

    // GET: api/EnvioComunicacion
    [HttpGet]
    public async Task<IActionResult> ObtenerEnvios()
    {
        var usuarioId = ObtenerUsuarioId();

        if (usuarioId == null)
            return Unauthorized();

        if (User.IsInRole("Administrador"))
        {
            var todosLosEnvios = await _envioService
                .ObtenerEnviosAdministradorAsync(usuarioId.Value);

            return Ok(todosLosEnvios);
        }

        var envios = await _envioService
            .ObtenerEnviosAsync(usuarioId.Value);

        return Ok(envios);
    }

    // GET: api/EnvioComunicacion/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> ObtenerEnvioPorId(int id)
    {
        var usuarioId = ObtenerUsuarioId();

        if (usuarioId == null)
            return Unauthorized();

        var esAdministrador = User.IsInRole("Administrador");

        var envio = await _envioService.ObtenerEnvioPorIdAsync(
            id,
            usuarioId.Value,
            esAdministrador
        );

        if (envio == null)
            return NotFound(new { mensaje = "Envío no encontrado." });

        return Ok(envio);
    }

    // PUT: api/EnvioComunicacion/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> ActualizarEnvio(int id,
    [FromBody] EnvioComunicacionUpdateDto dto)
    {
        var usuarioId = ObtenerUsuarioId();

        if (usuarioId == null)
            return Unauthorized();

        var resultado = await _envioService.ActualizarEnvioAsync(
            id,
            dto,
            usuarioId.Value,
            User.IsInRole("Administrador")
        );

        if (resultado == null)
            return NotFound(new { mensaje = "Envío no encontrado o sin permisos." });

        return Ok(resultado);
    }

    // PATCH: api/EnvioComunicacion/{id}/leido
    [HttpPatch("{id}/leido")]
    public async Task<IActionResult> MarcarComoLeido(int id)
    {
        var usuarioId = ObtenerUsuarioId();

        if (usuarioId == null)
            return Unauthorized(new { mensaje = "No se pudo identificar al usuario." });

        var resultado = await _envioService.MarcarComoLeidoAsync(
            id,
            usuarioId.Value
        );

        if (!resultado)
            return NotFound(new { mensaje = "Envío no encontrado o sin permisos para leerlo." });

        return NoContent();
    }

    // DELETE: api/EnvioComunicacion/{id}
    [HttpDelete("{id}")]
[Authorize(Roles = "Administrador")]
    public async Task<IActionResult> EliminarEnvio(int id)
    {
        var eliminado = await _envioService.EliminarEnvioAsync(id);

        if (!eliminado)
        {
            var existe = await _envioService.ExisteEnvioAsync(id);

            if (!existe)
                return NotFound(new { mensaje = "Envío no encontrado." });

            return Conflict(new
            {
                mensaje = "No se puede eliminar esta comunicación porque tiene notificaciones relacionadas."
            });
        }

        return NoContent();
    }
}
