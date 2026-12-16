using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Json;
using AspNet.Security.OAuth.Discord;
using AspNet.Security.OAuth.GitHub;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;

namespace backend.Infrastructure.DependencyInjection;

public static class OAuthServiceExtensions
{
    // Cookie temporal: vive solo unos minutos mientras el usuario vuelve del proveedor
    public const string EsquemaExterno = "ExternalCookie";

    public static IServiceCollection AddOAuthProviders(this IServiceCollection services, IConfiguration config)
    {
        var auth = services.AddAuthentication()
            .AddCookie(EsquemaExterno, o =>
            {
                o.Cookie.Name = "viza.externo";
                o.ExpireTimeSpan = TimeSpan.FromMinutes(5);
                o.Cookie.SameSite = SameSiteMode.Lax;
            });

        // Cada proveedor se registra SOLO si tiene sus claves en el .env.
        // Así, a quien no las puso no se le cae la API al arrancar.

        var google = config.GetSection("Authentication:Google");
        if (!string.IsNullOrEmpty(google["ClientId"]))
        {
            auth.AddGoogle(GoogleDefaults.AuthenticationScheme, o =>
            {
                o.SignInScheme = EsquemaExterno;
                o.ClientId = google["ClientId"]!;
                o.ClientSecret = google["ClientSecret"]!;
                 
                o.ClaimActions.MapJsonKey("email_verified", "email_verified");
            });
        }

        var github = config.GetSection("Authentication:GitHub");
        if (!string.IsNullOrEmpty(github["ClientId"]))
        {
            auth.AddGitHub(GitHubAuthenticationDefaults.AuthenticationScheme, o =>
            {
                o.SignInScheme = EsquemaExterno;
                o.ClientId = github["ClientId"]!;
                o.ClientSecret = github["ClientSecret"]!;
                
                o.Scope.Add("user:email");

                // GitHub puede devolver correos SIN verificar. Pedimos la lista y usamos
                // solo el correo principal que esté verificado.
                o.Events.OnCreatingTicket = async ctx =>
                {
                    using var req = new HttpRequestMessage(HttpMethod.Get, "https://api.github.com/user/emails");
                    req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", ctx.AccessToken);
                    req.Headers.UserAgent.ParseAdd("VizaDesign");
                    req.Headers.Accept.ParseAdd("application/vnd.github+json");

                    using var res = await ctx.Backchannel.SendAsync(req, ctx.HttpContext.RequestAborted);
                    if (!res.IsSuccessStatusCode) return;

                    using var doc = JsonDocument.Parse(await res.Content.ReadAsStringAsync(ctx.HttpContext.RequestAborted));
                    foreach (var e in doc.RootElement.EnumerateArray())
                    {
                        if (e.GetProperty("primary").GetBoolean() && e.GetProperty("verified").GetBoolean())
                        {
                            var viejo = ctx.Identity?.FindFirst(ClaimTypes.Email);
                            if (viejo != null) ctx.Identity!.RemoveClaim(viejo);
                            ctx.Identity?.AddClaim(new Claim(ClaimTypes.Email, e.GetProperty("email").GetString()!));
                            ctx.Identity?.AddClaim(new Claim("email_verified", "true"));
                            break;
                        }
                    }
                };
            });
        }

        var discord = config.GetSection("Authentication:Discord");
        if (!string.IsNullOrEmpty(discord["ClientId"]))
        {
            auth.AddDiscord(DiscordAuthenticationDefaults.AuthenticationScheme, o =>
            {
                o.SignInScheme = EsquemaExterno;
                o.ClientId = discord["ClientId"]!;
                o.ClientSecret = discord["ClientSecret"]!;
                 
                o.Scope.Add("email");
                o.ClaimActions.MapJsonKey("email_verified", "verified");
            });
        }

        return services;
    }
}