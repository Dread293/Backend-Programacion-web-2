using System.Security.Claims;
using backend.Infrastructure.DependencyInjection;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;

namespace backend.Modules.Autenticacion;

[ApiController]
[Route("api/auth/oauth")]
public class OAuthController : ControllerBase
{
    private static readonly string[] Proveedores = { "Google", "GitHub", "Discord" };

    private readonly IAuthenticationSchemeProvider _esquemas;

    public OAuthController(IAuthenticationSchemeProvider esquemas)
    {
        _esquemas = esquemas;
    }

    // Muestra qué proveedores tienen sus claves cargadas desde el .env.
    // Se puede probar en Scalar para comprobar que el .env se leyó bien.
    [HttpGet("proveedores")]
    public async Task<IActionResult> ListarProveedores()
    {
        var todos = await _esquemas.GetAllSchemesAsync();
        var activos = todos.Select(e => e.Name).Where(n => Proveedores.Contains(n)).ToList();
        return Ok(activos);
    }

    // PASO 1: se abre en el NAVEGADOR (no en Scalar): /api/auth/oauth/login/google
    // Manda al usuario a la página de login del proveedor.
    [HttpGet("login/{proveedor}")]
    public async Task<IActionResult> Login(string proveedor)
    {
        var esquema = Proveedores.FirstOrDefault(p => p.Equals(proveedor, StringComparison.OrdinalIgnoreCase));
        if (esquema is null || await _esquemas.GetSchemeAsync(esquema) is null)
        {
            return NotFound(new { mensaje = "Proveedor no disponible o sin claves en el .env." });
        }

        // El destino de regreso es fijo en el servidor: nunca viene del cliente
        var props = new AuthenticationProperties { RedirectUri = "/api/auth/oauth/callback" };
        return Challenge(props, esquema);
    }

    // PASO 2: el proveedor devuelve al usuario aquí, ya autenticado.
    // ETAPA 1: solo mostramos lo que llegó. En la etapa 2 aquí se busca el usuario
    // en la tabla usuario por correo y se genera el JWT.
    [HttpGet("callback")]
    public async Task<IActionResult> Callback()
    {
        var resultado = await HttpContext.AuthenticateAsync(OAuthServiceExtensions.EsquemaExterno);
        await HttpContext.SignOutAsync(OAuthServiceExtensions.EsquemaExterno); // borra la cookie temporal

        if (!resultado.Succeeded || resultado.Principal is null)
        {
            return Unauthorized(new { mensaje = "No se pudo completar el inicio de sesión." });
        }

        var p = resultado.Principal;
        var verificado = string.Equals(p.FindFirstValue("email_verified"), "true", StringComparison.OrdinalIgnoreCase);

        return Ok(new
        {
            proveedor = p.Identity?.AuthenticationType,
            id = p.FindFirstValue(ClaimTypes.NameIdentifier),
            nombre = p.FindFirstValue(ClaimTypes.Name),
            correo = p.FindFirstValue(ClaimTypes.Email),
            correoVerificado = verificado
        });
    }
}