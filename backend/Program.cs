
using backend.Infrastructure.Data;
using backend.Infrastructure.DependencyInjection;
using backend.Infrastructure.WebSockets;
using backend.Modules;
using backend.Modules.Autenticacion;
using DotNetEnv;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

// Servicios generales

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Components ??= new Microsoft.OpenApi.OpenApiComponents();

        document.Components.SecuritySchemes ??= new Dictionary<string, Microsoft.OpenApi.IOpenApiSecurityScheme>();

        document.Components.SecuritySchemes.Add("Bearer",
            new Microsoft.OpenApi.OpenApiSecurityScheme
            {
                Type = Microsoft.OpenApi.SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "Introduce el token JWT."
            });

        return Task.CompletedTask;
    });
});

builder.Services.AddControllers();

// Autenticación OAuth
builder.Services.AddOAuthProviders(builder.Configuration);

// Autenticación JWT
builder.Services.AddJwtAuth(builder.Configuration);

// CORS para el frontend
var frontendUrl = (builder.Configuration["OAuth:FrontendUrl"] ?? "http://localhost:4200").TrimEnd('/');

builder.Services.AddCors(options => options.AddPolicy("Frontend", policy =>
    policy.WithOrigins(frontendUrl)
          .AllowAnyHeader()
          .AllowAnyMethod()
          .AllowCredentials()
          ));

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
builder.Services.AddScoped<ReporteService>();

// Autenticación y usuarios
builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<RolService>();
builder.Services.AddScoped<UsuarioService>();

// SignalR y notificaciones
builder.Services.AddSignalR();
builder.Services.AddScoped<NotificacionService>();
builder.Services.AddScoped<AlertaService>();

// Finanzas
builder.Services.AddScoped<PagoService>();
builder.Services.AddScoped<ReciboService>();

// Comunicaciones
builder.Services.AddScoped<EnvioComunicacionService>();

var app = builder.Build();

// Configuración de desarrollo
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.AddPreferredSecuritySchemes("Bearer");
    });
    app.MapGet("/", () => Results.Redirect("/scalar/v1"));
}

// Creación de roles base y administrador inicial
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    await DbSeeder.SembrarAsync(scope.ServiceProvider);
}

app.UseHttpsRedirection();

// CORS antes de autenticación y autorización
app.UseCors("Frontend");

app.UseAuthentication();
app.UseAuthorization();

// Controladores
app.MapControllers();

// Hub de notificaciones
app.MapHub<NotificacionHub>("/hubs/notificaciones");

app.Run();
