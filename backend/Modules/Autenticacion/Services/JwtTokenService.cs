using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace backend.Modules.Autenticacion;

// Crea el JWT que el frontend guarda y manda en cada petición protegida.
public class JwtTokenService
{
    private readonly IConfiguration _config;

    public JwtTokenService(IConfiguration config)
    {
        _config = config;
    }

    public string Generar(Usuario usuario)
    {
        var clave = _config["Jwt:Key"]
            ?? throw new InvalidOperationException("Falta Jwt__Key en el .env");
        var minutos = int.TryParse(_config["Jwt:ExpiresMinutes"], out var m) ? m : 60;

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = _config["Jwt:Issuer"],
            Audience = _config["Jwt:Audience"],
            Expires = DateTime.UtcNow.AddMinutes(minutos),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(clave)),
                SecurityAlgorithms.HmacSha256),
            Claims = new Dictionary<string, object>
            {
                ["sub"] = usuario.UsuarioId.ToString(),
                ["email"] = usuario.Correo ?? "",
                ["name"] = usuario.Nombre ?? "",
                ["role"] = usuario.Rol?.Nombre ?? ""
            }
        };

        return new JsonWebTokenHandler().CreateToken(descriptor);
    }
}