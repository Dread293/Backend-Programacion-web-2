using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Modules.Autenticacion;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _service;

    public AuthController(AuthService service)
    {
        _service = service;
    }
        // Inicio de sesión con correo y contraseña. Devuelve el mismo tipo de JWT que el login OAuth.
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult> Login(LoginDto dto)
    {
        try
        {
            var respuesta = await _service.Login(dto);
            return Ok(respuesta);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }
        // Requiere el header  Authorization: Bearer {token}
    [Authorize]
    [HttpPost("cambiar-contrasena")]
    public async Task<ActionResult> CambiarContrasena(CambiarContrasenaDto dto)
    {
        if (!int.TryParse(User.FindFirstValue("sub"), out var idUsuario))
            return Unauthorized(new { mensaje = "Token inválido." });

        try
        {
            await _service.CambiarContrasena(idUsuario, dto);
            return Ok(new { mensaje = "Contraseña actualizada." });
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }
}