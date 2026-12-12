using backend.Infrastructure.Data;
using backend.Infrastructure.DependencyInjection;
using backend.Modules;
using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;                            


Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddOpenApi();                          
builder.Services.AddControllers();
builder.Services.AddOAuthProviders(builder.Configuration);   

//conexion
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
});

//servicios
builder.Services.AddScoped<ProveedorService>();
builder.Services.AddScoped<CompraService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())                    
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    app.MapGet("/", () => Results.Redirect("/scalar/v1"));
}

app.UseHttpsRedirection();
app.UseAuthentication();    
app.UseAuthorization();
app.MapControllers();

app.Run();