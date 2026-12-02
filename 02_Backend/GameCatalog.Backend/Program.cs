using System.Text;
using GameCatalog.Repositorio.Contexto;
using Microsoft.EntityFrameworkCore;
using GameCatalog.Repositorio.Interfaces;
using GameCatalog.Repositorio.Implementaciones.RepositoriosEF;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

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

var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("No se ha configurado la clave JWT.");

var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];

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
builder.Services.AddSwaggerGen();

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
