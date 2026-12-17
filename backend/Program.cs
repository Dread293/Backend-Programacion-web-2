using backend.Infrastructure.Data;
using backend.Infrastructure.DependencyInjection;
using backend.Modules;
using backend.Modules.Autenticacion;
using DotNetEnv;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddOAuthProviders(builder.Configuration);

// NUEVO: JWT y CORS
builder.Services.AddJwtAuth(builder.Configuration);
var frontendUrl = (builder.Configuration["OAuth:FrontendUrl"] ?? "http://localhost:4200").TrimEnd('/');
builder.Services.AddCors(o => o.AddPolicy("Frontend", p =>
    p.WithOrigins(frontendUrl).AllowAnyHeader().AllowAnyMethod()));

//conexion
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
});

//servicios
builder.Services.AddScoped<ProveedorService>();
builder.Services.AddScoped<CompraService>();
builder.Services.AddScoped<ReporteService>();

// Autenticación y usuarios (Carlos)
builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<RolService>();
builder.Services.AddScoped<UsuarioService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    app.MapGet("/", () => Results.Redirect("/scalar/v1"));
}

// Solo en desarrollo: crea los roles base y el primer administrador (ver DbSeeder)
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    await DbSeeder.SembrarAsync(scope.ServiceProvider);
}

app.UseHttpsRedirection();
app.UseCors("Frontend");    // NUEVO: va antes de UseAuthentication
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();