
using backend.Infrastructure.Data;
using backend.Infrastructure.DependencyInjection;
using backend.Infrastructure.WebSockets;
using backend.Modules;
using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

// Servicios generales
builder.Services.AddOpenApi();
builder.Services.AddControllers();

// Autenticación OAuth
builder.Services.AddOAuthProviders(builder.Configuration);

// Conexión a PostgreSQL
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    );
});

// Servicios existentes
builder.Services.AddScoped<ProveedorService>();
builder.Services.AddScoped<CompraService>();

// Servicio de comunicación en tiempo real
builder.Services.AddSignalR();
builder.Services.AddScoped<NotificacionService>();
builder.Services.AddScoped<AlertaService>();

var app = builder.Build();

// Configuración de desarrollo
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    app.MapGet("/", () => Results.Redirect("/scalar/v1"));
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

// Controladores
app.MapControllers();

// Hub de notificaciones
app.MapHub<NotificacionHub>("/hubs/notificaciones");

app.Run();
