using System.Text;
using GameCatalog.Repositorio.Contexto;
using Microsoft.EntityFrameworkCore;
using GameCatalog.Repositorio.Interfaces;
using GameCatalog.Repositorio.Implementaciones.RepositoriosEF;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<GameCatalog.Repositorio.Implementaciones.ImportadoresEF.ImportadorCsvEF>();

// Add services to the container.
var connectionString = builder.Configuration
    .GetConnectionString("GameCatalog")
    ?? throw new InvalidOperationException(
        "No se ha encontrado la cadena de conexión GameCatalog.");

builder.Services.AddDbContext<GameCatalogDbContext>(options =>
    options.UseMySQL(connectionString));

// Configuración de la base de datos
builder.Services.Configure<GameCatalog.Backend.Configuracion.BaseDatosOptions>(
    builder.Configuration.GetSection("ConnectionStrings"));

// Configuración de autenticación
builder.Services.Configure<GameCatalog.Backend.Configuracion.JwtOptions>(
    builder.Configuration.GetSection("Jwt"));

// Credenciales de acceso
builder.Services.Configure<GameCatalog.Backend.Configuracion.UsuarioOptions>(
    builder.Configuration.GetSection("Usuario"));

builder.Services.AddScoped<IVideojuegoRepositorio, VideojuegoRepositorioEF>();
builder.Services.AddScoped<IGeneroRepositorio, GeneroRepositorioEF>();
builder.Services.AddScoped<IPlataformaRepositorio, PlataformaRepositorioEF>();
builder.Services.AddScoped<IPublisherRepositorio, PublisherRepositorioEF>();
builder.Services.AddScoped<GameCatalog.Backend.Servicios.ITokenService,
    GameCatalog.Backend.Servicios.TokenService>();

var jwtKey = builder.Configuration["Jwt:Key"];

if (string.IsNullOrWhiteSpace(jwtKey))
{
    throw new InvalidOperationException(
        "No se ha configurado la clave JWT.");
}

var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];

if (string.IsNullOrWhiteSpace(jwtIssuer) ||
    string.IsNullOrWhiteSpace(jwtAudience))
{
    throw new InvalidOperationException(
        "No se han configurado correctamente el emisor y la audiencia JWT.");
}

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = jwtIssuer,

        ValidateAudience = true,
        ValidAudience = jwtAudience,

        ValidateLifetime = true,

        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtKey)),

        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Introduce tu token JWT."
    });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
