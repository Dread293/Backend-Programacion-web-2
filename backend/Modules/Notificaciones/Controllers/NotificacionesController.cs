using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Modules;

[ApiController]
[Route("api/notificaciones")]
[Authorize]
public class NotificacionesController : ControllerBase
{
    private readonly NotificacionService _notificacionService;

    public NotificacionesController(NotificacionService notificacionService)
    {
        _notificacionService = notificacionService;
    }

    // Obtener el ID del usuario autenticado desde el JWT.
    private int? ObtenerUsuarioId()
    {
        var usuarioId = User.FindFirstValue("sub");

        if (int.TryParse(usuarioId, out var id))
            return id;

        return null;
    }

    private bool EsAdministrador()
    {
        return User.IsInRole("Administrador");
    }

    // POST: api/notificaciones
    // Solamente administradores pueden crear notificaciones.
    [HttpPost]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> CrearNotificacion(
        [FromBody] NotificacionCreateDto dto)
    {
        try
        {
            var resultado =
                await _notificacionService.CrearNotificacionAsync(dto);

            return CreatedAtAction(
                nameof(ObtenerNotificacionPorId),
                new { id = resultado.IdNotificacion },
                resultado
            );
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                mensaje = ex.Message
            });
        }
    }


    // GET: api/notificaciones
    // Solamente administradores pueden consultar todas.
    [HttpGet]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> ObtenerNotificaciones()
    {
        var notificaciones =
            await _notificacionService.ObtenerNotificacionesAsync();

        return Ok(notificaciones);
    }

    // GET: api/notificaciones/{id}
    // El propietario o un administrador pueden consultar.
    [HttpGet("{id}")]
    public async Task<IActionResult> ObtenerNotificacionPorId(int id)
    {
        var notificacion =
            await _notificacionService.ObtenerNotificacionPorIdAsync(id);

        if (notificacion == null)
            return NotFound(new { mensaje = "Notificacion no encontrada." });

        var usuarioId = ObtenerUsuarioId();

        if (!EsAdministrador() &&
            (usuarioId == null || notificacion.IdUsuario != usuarioId))
        {
            return Forbid();
        }

        return Ok(notificacion);
    }

    // GET: api/notificaciones/mis-notificaciones
    // El usuario solamente consulta sus propias notificaciones.
    [HttpGet("mis-notificaciones")]
    public async Task<IActionResult> ObtenerMisNotificaciones()
    {
        var usuarioId = ObtenerUsuarioId();

        if (usuarioId == null)
            return Unauthorized();

        var notificaciones =
            await _notificacionService.ObtenerNotificacionesUsuarioAsync(
                usuarioId.Value
            );

        return Ok(notificaciones);
    }

    // PUT: api/notificaciones/{id}
    // Solamente administradores pueden actualizar.
    [HttpPut("{id}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> ActualizarNotificacion(
        int id,
        [FromBody] NotificacionUpdateDto dto)
    {
        var resultado =
            await _notificacionService.ActualizarNotificacionAsync(id, dto);

        if (resultado == null)
            return NotFound(new { mensaje = "Notificacion no encontrada." });

        return Ok(resultado);
    }

    // PUT: api/notificaciones/{notificacionId}/leida
    // El propietario marca su propia notificacion como leida.
    [HttpPut("{notificacionId}/leida")]
    public async Task<IActionResult> MarcarComoLeida(int notificacionId)
    {
        var usuarioId = ObtenerUsuarioId();

        if (usuarioId == null)
            return Unauthorized();

        var resultado =
            await _notificacionService.MarcarComoLeidaAsync(
                notificacionId,
                usuarioId.Value
            );

        if (!resultado)
            return NotFound(new { mensaje = "Notificacion no encontrada." });

        return Ok(new { mensaje = "Notificacion marcada como leida." });
    }

    // DELETE: api/notificaciones/{id}
    // Solamente administradores pueden eliminar.
    [HttpDelete("{id}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> EliminarNotificacion(int id)
    {
        var eliminado =
            await _notificacionService.EliminarNotificacionAsync(id);

        if (!eliminado)
            return NotFound(new { mensaje = "Notificacion no encontrada." });

        return NoContent();
    }
}
