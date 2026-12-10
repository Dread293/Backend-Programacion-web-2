using backend.Infrastructure.DependencyInjection;   
using DotNetEnv;                                    
using Scalar.AspNetCore;                            


Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddOpenApi();                          
builder.Services.AddControllers();
builder.Services.AddOAuthProviders(builder.Configuration);   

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