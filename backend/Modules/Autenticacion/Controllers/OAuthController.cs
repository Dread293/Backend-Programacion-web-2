using System.Security.Claims;
using backend.Infrastructure.Data;
using backend.Infrastructure.DependencyInjection;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Modules.Autenticacion;

[ApiController]
[Route("api/auth/oauth")]
public class OAuthController : ControllerBase
{
    private static readonly string[] Proveedores = { "Google", "GitHub", "Discord" };

    private readonly IAuthenticationSchemeProvider _esquemas;
    private readonly ApplicationDbContext _db;
    private readonly JwtTokenService _jwt;
    private readonly IConfiguration _config;

    public OAuthController(
        IAuthenticationSchemeProvider esquemas,
        ApplicationDbContext db,
        JwtTokenService jwt,
        IConfiguration config)
    {
        _esquemas = esquemas;
        _db = db;
        _jwt = jwt;
        _config = config;
    }

    // Lista los proveedores que tienen sus claves cargadas desde el .env.
    [HttpGet("proveedores")]
    public async Task<IActionResult> ListarProveedores()
    {
        var todos = await _esquemas.GetAllSchemesAsync();
        var activos = todos.Select(e => e.Name).Where(n => Proveedores.Contains(n)).ToList();
        return Ok(activos);
    }

    // PASO 1: el frontend manda al usuario del navegador a esta URL:
    //   {api}/api/auth/oauth/login/google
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

    // PASO 2: el proveedor devuelve al usuario aquí. Se busca en la tabla Usuarios
    // por correo verificado, se genera el JWT y se redirige al frontend:
    //   {frontend}/auth/callback#token=...   (éxito)
    //   {frontend}/auth/callback#error=...   (fallo)
    [HttpGet("callback")]
    public async Task<IActionResult> Callback()
    {
        var frontend = (_config["OAuth:FrontendUrl"] ?? "http://localhost:4200").TrimEnd('/');
        var destino = $"{frontend}/auth/callback";

        var resultado = await HttpContext.AuthenticateAsync(OAuthServiceExtensions.EsquemaExterno);
        await HttpContext.SignOutAsync(OAuthServiceExtensions.EsquemaExterno); // borra la cookie temporal

        if (!resultado.Succeeded || resultado.Principal is null)
        {
            return Redirect($"{destino}#error=login_fallido");
        }

        var p = resultado.Principal;
        var correo = p.FindFirstValue(ClaimTypes.Email);
        var verificado = string.Equals(p.FindFirstValue("email_verified"), "true", StringComparison.OrdinalIgnoreCase);

        if (string.IsNullOrWhiteSpace(correo) || !verificado)
        {
            return Redirect($"{destino}#error=correo_no_verificado");
        }

        var correoNorm = correo.Trim().ToLower();
        var usuario = await _db.Usuarios
            .Include(u => u.Rol)
            .FirstOrDefaultAsync(u => u.Correo != null
                                      && u.Correo.ToLower() == correoNorm
                                      && u.DeletedAt == null);

        if (usuario is null)
        {
            return Redirect($"{destino}#error=usuario_no_registrado");
        }

        if (string.Equals(usuario.Estado, "Inactivo", StringComparison.OrdinalIgnoreCase))
        {
            return Redirect($"{destino}#error=usuario_inactivo");
        }

        usuario.UltimoAcceso = DateTimeOffset.UtcNow;
        await _db.SaveChangesAsync();

        var token = _jwt.Generar(usuario);
        return Redirect($"{destino}#token={Uri.EscapeDataString(token)}");
    }

    // El frontend lo llama con el header  Authorization: Bearer {token}
    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        return Ok(new
        {
            id = User.FindFirstValue("sub"),
            nombre = User.FindFirstValue("name"),
            correo = User.FindFirstValue("email"),
            rol = User.FindFirstValue("role")
        });
    }
}