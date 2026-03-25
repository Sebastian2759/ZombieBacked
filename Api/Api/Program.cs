using Adapters;
using Api.Authentication;
using Api.Handlers;
using Application.Behaviors;
using Asp.Versioning.Conventions;
using Infraestructure;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Persistence;
using Scalar.AspNetCore;
using System.Reflection;
using System.Text;
using ApiKeyOptions = Api.Authentication.ApiKeyOptions;

var builder = WebApplication.CreateBuilder(args);

// -----------------------------------------------------------------------
// Controladores
// -----------------------------------------------------------------------
builder.Services.AddControllers();

// -----------------------------------------------------------------------
// OpenAPI (.NET 10 built-in — reemplaza Swashbuckle)
// UI:  /scalar/v1
// JSON: /openapi/v1.json
// -----------------------------------------------------------------------
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((doc, ctx, ct) =>
    {
        doc.Info = new OpenApiInfo
        {
            Title       = "Plantilla CleanCode API",
            Version     = "v1",
            Description = "Demo: Clean Architecture + CQRS + MediatR + .NET 10"
        };

        doc.Components ??= new OpenApiComponents();
        doc.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();

        // Bearer JWT
        doc.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
        {
            Type         = SecuritySchemeType.Http,
            Scheme       = "bearer",
            BearerFormat = "JWT",
            Description  = "Token obtenido en POST /api/v1/auth/token. Ingresa solo el token (sin 'Bearer ')."
        };

        // API Key
        doc.Components.SecuritySchemes["ApiKey"] = new OpenApiSecurityScheme
        {
            Type        = SecuritySchemeType.ApiKey,
            In          = ParameterLocation.Header,
            Name        = builder.Configuration["ApiKey:HeaderName"] ?? "X-Api-Key",
            Description = "Clave estática configurada en ApiKey:Key (appsettings)."
        };





        return Task.CompletedTask;
    });
});

// -----------------------------------------------------------------------
// Versionamiento de API por namespace (v1, v2, ...)
// -----------------------------------------------------------------------
builder.Services.AddApiVersioning(options =>
{
    options.ReportApiVersions = true;
})
.AddMvc(options =>
{
    options.Conventions.Add(new VersionByNamespaceConvention());
})
.AddApiExplorer(options =>
{
    options.GroupNameFormat           = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});

// -----------------------------------------------------------------------
// CORS
// -----------------------------------------------------------------------
const string CorsPolicy = "CorsPolicy";
var allowedOrigins = builder.Configuration
    .GetSection("AllowedOrigins")
    .Get<string[]>() ?? [];

builder.Services.AddCors(options =>
{
    options.AddPolicy(CorsPolicy, policy =>
    {
        if (allowedOrigins.Contains("*"))
            policy.AllowAnyOrigin();
        else
            policy.WithOrigins(allowedOrigins);

        policy.AllowAnyMethod().AllowAnyHeader();
    });
});

// -----------------------------------------------------------------------
// Autenticación: JWT Bearer (simétrico) + API Key — multi-scheme
// -----------------------------------------------------------------------
var jwtSecret = builder.Configuration["Jwt:Secret"]
    ?? throw new InvalidOperationException("Falta Jwt:Secret en la configuración.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey         = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
            ValidateIssuer           = true,
            ValidIssuer              = builder.Configuration["Jwt:Issuer"],
            ValidateAudience         = true,
            ValidAudience            = builder.Configuration["Jwt:Audience"],
            ValidateLifetime         = true,
            ClockSkew                = TimeSpan.Zero   // sin margen extra al expirar
        };

        options.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = ctx =>
            {
                ctx.HttpContext.RequestServices
                    .GetRequiredService<ILogger<Program>>()
                    .LogWarning("JWT auth failed: {Error}", ctx.Exception.Message);
                return Task.CompletedTask;
            }
        };
    })
    // API Key como esquema alternativo
    // Uso: [Authorize(AuthenticationSchemes = ApiKeyDefaults.SchemeName)]
    .AddScheme<ApiKeyOptions, ApiKeyAuthHandler>(ApiKeyDefaults.SchemeName, options =>
    {
        options.HeaderName = builder.Configuration["ApiKey:HeaderName"] ?? "X-Api-Key";
        options.Key        = builder.Configuration["ApiKey:Key"] ?? string.Empty;
    });

// -----------------------------------------------------------------------
// Autorización — políticas reutilizables
// -----------------------------------------------------------------------
builder.Services.AddAuthorization(options =>
{
    // Acepta Bearer JWT  **o**  API Key — ideal para endpoints de integración
    options.AddPolicy("BearerOrApiKey", policy =>
        policy
            .AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme, ApiKeyDefaults.SchemeName)
            .RequireAuthenticatedUser());

    // Solo JWT (usuarios humanos con roles)
    options.AddPolicy("JwtOnly", policy =>
        policy
            .AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme)
            .RequireAuthenticatedUser());

    // Solo API Key (integraciones máquina a máquina)
    options.AddPolicy("ApiKeyOnly", policy =>
        policy
            .AddAuthenticationSchemes(ApiKeyDefaults.SchemeName)
            .RequireAuthenticatedUser());

    options.AddPolicy("DefensorPolicy", policy =>
       policy
           .AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme, ApiKeyDefaults.SchemeName)
           .RequireAuthenticatedUser()
           .RequireRole("Defensor", "Admin"));
});

// -----------------------------------------------------------------------
// Servicios de aplicación
// -----------------------------------------------------------------------
builder.Services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();

builder.Services.AddAdapterServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddPersistenceServices(builder.Configuration);

// -----------------------------------------------------------------------
// MediatR + ValidationBehavior (pipeline)
// -----------------------------------------------------------------------
var applicationAssembly = Assembly.Load("Application");

builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(applicationAssembly));

builder.Services.AddTransient(
    typeof(IPipelineBehavior<,>),
    typeof(ValidationBehavior<,>));

// -----------------------------------------------------------------------
// TimeProvider (.NET 8+): inyectable y testeable
// -----------------------------------------------------------------------
builder.Services.AddSingleton(TimeProvider.System);

// -----------------------------------------------------------------------
// Manejo global de excepciones (IExceptionHandler, .NET 8+)
// -----------------------------------------------------------------------
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// -----------------------------------------------------------------------
// Build
// -----------------------------------------------------------------------
var app = builder.Build();

// -----------------------------------------------------------------------
// Pipeline
// -----------------------------------------------------------------------

// Debe ir primero: captura excepciones de todo el pipeline
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options => options.Title = "Plantilla CleanCode");
}

app.UseHttpsRedirection();
app.UseCors(CorsPolicy);
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

// Exponer Program para pruebas de integración
public partial class Program { }
