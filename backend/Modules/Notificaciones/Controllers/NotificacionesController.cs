using Microsoft.AspNetCore.Mvc;

namespace backend.Modules;

[ApiController]
[Route("api/notificaciones")]
public class NotificacionesController : ControllerBase
{
    private readonly NotificacionService _notificacionService;

    public NotificacionesController(
        NotificacionService notificacionService)
    {
        _notificacionService = notificacionService;
    }

    // Crear una notificación
    [HttpPost]
    public async Task<IActionResult> CrearNotificacion(
        [FromBody] NotificacionCreateDto dto)
    {
        var resultado =
            await _notificacionService.CrearNotificacionAsync(dto);

        return Ok(resultado);
    }

    // Obtener las notificaciones de un usuario
    [HttpGet("usuario/{usuarioId}")]
    public async Task<IActionResult> ObtenerNotificaciones(
        int usuarioId)
    {
        var notificaciones =
            await _notificacionService
                .ObtenerNotificacionesUsuarioAsync(usuarioId);

        return Ok(notificaciones);
    }

    // Marcar una notificación como leída
    [HttpPut("{notificacionId}/leida/usuario/{usuarioId}")]
    public async Task<IActionResult> MarcarComoLeida(
        int notificacionId,
        int usuarioId)
    {
        var resultado =
            await _notificacionService.MarcarComoLeidaAsync(
                notificacionId,
                usuarioId
            );

        if (!resultado)
        {
            return NotFound(new
            {
                mensaje = "Notificación no encontrada."
            });
        }

        return Ok(new
        {
            mensaje = "Notificación marcada como leída."
        });
    }
}
