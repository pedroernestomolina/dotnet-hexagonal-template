using System.Text;
using API.Extensions;
using API.Middleware;
using API.Models;
using Application.DependencyInjection;
using Infrastructure.Adapters;
using Infrastructure.DependencyInjection;
using Infrastructure.Factory;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using QuestPDF.Infrastructure;

// Carga variables del archivo .env antes de construir la configuración,
// de modo que ConnectionStrings__DefaultConnection, Jwt__*, Resend__* queden disponibles.
DotEnvLoader.CargarSiExiste();

var builder = WebApplication.CreateBuilder(args);

// Licencia Community de QuestPDF (obligatoria para generar PDFs).
QuestPDF.Settings.License = LicenseType.Community;

// ── 1. Capas de la arquitectura hexagonal ─────────────────────────────────
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// ── 2. Compresión de respuestas ───────────────────────────────────────────
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<GzipCompressionProvider>();
    options.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(["application/json"]);
});

// ── 3. CORS ───────────────────────────────────────────────────────────────
// AllowCredentials es necesario para SignalR (WebSockets).
// En producción reemplace SetIsOriginAllowed por WithOrigins("https://su-dominio").
var origenesPermitidos = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        if (origenesPermitidos.Length > 0)
        {
            policy.WithOrigins(origenesPermitidos);
        }
        else
        {
            policy.SetIsOriginAllowed(_ => true);
        }

        policy.AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

// ── 4. Tiempo real (SignalR) ──────────────────────────────────────────────
builder.Services.AddSignalR();

// ── 5. MVC + Swagger ──────────────────────────────────────────────────────
// Las respuestas de validación de DataAnnotations se normalizan a ApiResponse.
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var errores = context.ModelState
                .SelectMany(entry => entry.Value?.Errors ?? [])
                .Select(error => error.ErrorMessage)
                .Where(mensaje => !string.IsNullOrWhiteSpace(mensaje))
                .ToList();

            return new Microsoft.AspNetCore.Mvc.BadRequestObjectResult(
                ApiResponse<object>.ErrorResponse(
                    "Se encontraron errores de validación.",
                    errores,
                    ApiErrorCodes.ValidationError));
        };
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "HexApiBase API",
        Version = "v1",
        Description = "API .NET 8 con arquitectura hexagonal. Todos los endpoints son POST."
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Ingrese el token JWT (sin el prefijo 'Bearer')."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// ── 6. Autenticación JWT ──────────────────────────────────────────────────
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Falta configurar Jwt:Key");
var jwtIssuer = builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException("Falta configurar Jwt:Issuer");
var jwtAudience = builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException("Falta configurar Jwt:Audience");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ClockSkew = TimeSpan.Zero
        };

        // Respuestas 401/403 con el mismo contrato ApiResponse del resto de la API.
        options.Events = new JwtBearerEvents
        {
            OnChallenge = async context =>
            {
                context.HandleResponse();
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/json";

                var tokenExpirado = context.AuthenticateFailure is SecurityTokenExpiredException;
                await context.Response.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    tokenExpirado ? "Token expirado." : "No autorizado: token inválido o ausente.",
                    errorCode: tokenExpirado ? ApiErrorCodes.TokenExpiro : ApiErrorCodes.TokenInvalido));
            },
            OnForbidden = async context =>
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                context.Response.ContentType = "application/json";

                await context.Response.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Acceso denegado: no tiene permisos sobre este recurso.",
                    errorCode: ApiErrorCodes.AccesoDenegado));
            },
            // Permite autenticar conexiones de SignalR mediante query string.
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                if (!string.IsNullOrEmpty(accessToken)
                    && context.HttpContext.Request.Path.StartsWithSegments("/hub"))
                {
                    context.Token = accessToken;
                }

                return Task.CompletedTask;
            }
        };
    });

// Políticas de autorización de ejemplo. Agregue las suyas según los roles del proyecto.
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("UsuarioAutenticado", policy => policy.RequireAuthenticatedUser());
    options.AddPolicy("SoloAdmin", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireAssertion(context =>
            context.User.TieneRol("Admin") || context.User.TieneRol("SuperAdmin"));
    });
});

// ── 7. Health checks (Regla 13) ───────────────────────────────────────────
var connectionString = builder.Configuration.GetConnectionString(MySqlConnectionFactory.NombreConexion);
var healthChecks = builder.Services.AddHealthChecks();
if (!string.IsNullOrWhiteSpace(connectionString))
{
    healthChecks.AddMySql(connectionString, name: "mysql", tags: ["db"]);
}

var app = builder.Build();

// ── 8. Pipeline (el orden importa) ────────────────────────────────────────
app.UseMiddleware<GlobalExceptionMiddleware>(); // 1º: captura cualquier excepción
app.UseResponseCompression();                   // 2º: comprime la respuesta
app.UseCors();                                  // 3º: aplica CORS

// Carpeta pública para los archivos subidos (imágenes).
var uploadRoot = Path.Combine(app.Environment.ContentRootPath, "upload");
Directory.CreateDirectory(uploadRoot);
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(uploadRoot),
    RequestPath = "/upload"
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<NotificacionesHub>("/hub/notificaciones");
app.MapHealthChecks("/health");

app.Run();

/// <summary>
/// Carga en el entorno del proceso las variables definidas en un archivo .env,
/// respetando las que ya estén definidas (contenedor, CI, shell).
/// Busca el archivo en el directorio actual y hasta tres niveles hacia arriba,
/// de modo que funcione tanto en `dotnet run` desde src/API como desde la raíz.
/// </summary>
internal static class DotEnvLoader
{
    public static void CargarSiExiste()
    {
        var directorio = new DirectoryInfo(Directory.GetCurrentDirectory());

        for (var nivel = 0; nivel < 4 && directorio is not null; nivel++)
        {
            var rutaEnv = Path.Combine(directorio.FullName, ".env");
            if (File.Exists(rutaEnv))
            {
                Cargar(rutaEnv);
                return;
            }

            directorio = directorio.Parent;
        }
    }

    private static void Cargar(string rutaEnv)
    {
        foreach (var lineaCruda in File.ReadAllLines(rutaEnv))
        {
            var linea = lineaCruda.Trim();
            if (string.IsNullOrWhiteSpace(linea) || linea.StartsWith('#'))
            {
                continue;
            }

            var separador = linea.IndexOf('=');
            if (separador <= 0)
            {
                continue;
            }

            var clave = linea[..separador].Trim();
            var valor = linea[(separador + 1)..].Trim().Trim('"');

            if (string.IsNullOrWhiteSpace(clave))
            {
                continue;
            }

            // No sobrescribe variables ya presentes en el entorno del proceso.
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(clave)))
            {
                Environment.SetEnvironmentVariable(clave, valor);
            }
        }
    }
}
