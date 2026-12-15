using backend.Modules;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace backend.Infrastructure.Data;

// Solo en Development: crea los 4 roles base y un primer administrador para poder probar el login.
// Sin un usuario inicial no hay forma de entrar a la API para crear los demás.
public static class DbSeeder
{
    private static readonly string[] RolesBase = { "Administrador", "Secretaria", "Disenador", "PersonalTaller" };

    public static async Task SembrarAsync(IServiceProvider sp)
    {
        var logger = sp.GetRequiredService<ILoggerFactory>().CreateLogger("DbSeeder");

        try
        {
            var db = sp.GetRequiredService<ApplicationDbContext>();
            var config = sp.GetRequiredService<IConfiguration>();
            var hasher = sp.GetRequiredService<IPasswordHasher<Usuario>>();
            var ahora = DateTimeOffset.UtcNow;

            foreach (var nombre in RolesBase)
            {
                if (!await db.Roles.AnyAsync(r => r.Nombre == nombre && r.DeletedAt == null))
                    db.Roles.Add(new Rol { Nombre = nombre, CreatedAt = ahora, UpdatedAt = ahora });
            }
            await db.SaveChangesAsync();
                var correo = config["Seed:AdminCorreo"]?.Trim().ToLowerInvariant();
            var contrasena = config["Seed:AdminContrasena"];
            if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrWhiteSpace(contrasena))
            {
                logger.LogInformation("Seed: sin Seed__AdminCorreo / Seed__AdminContrasena en el .env; no se crea administrador.");
                return;
            }

            if (await db.Usuarios.AnyAsync(u => u.Correo != null && u.Correo.ToLower() == correo && u.DeletedAt == null))
                return;

            var rolAdmin = await db.Roles.FirstAsync(r => r.Nombre == "Administrador" && r.DeletedAt == null);

            var admin = new Usuario
            {
                Nombre = config["Seed:AdminNombre"] ?? "Administrador",
                Correo = correo,
                Estado = "Activo",
                Rol = rolAdmin,
                CreatedAt = ahora,
                UpdatedAt = ahora,
                Administrador = new Administrador { NivelAcceso = "Total" }
            };
            admin.Contrasena = hasher.HashPassword(admin, contrasena);

            db.Usuarios.Add(admin);
            await db.SaveChangesAsync();

            logger.LogInformation("Seed: administrador inicial creado ({Correo}).", correo);
        }
        catch (Exception ex)
        {
            // Típico: la base o las migraciones aún no existen (dotnet ef database update).
            logger.LogWarning(ex, "Seed omitido. ¿Ya aplicaste las migraciones con 'dotnet ef database update'?");
        }
    }
}