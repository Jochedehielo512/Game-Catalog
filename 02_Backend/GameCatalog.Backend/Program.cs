using GameCatalog.Repositorio.Contexto;
using Microsoft.EntityFrameworkCore;
using GameCatalog.Repositorio.Interfaces;
using GameCatalog.Repositorio.Implementaciones.RepositoriosEF;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<GameCatalog.Repositorio.Implementaciones.ImportadoresEF.ImportadorCsvEF>();

// Add services to the container.
var connectionString = builder.Configuration
    .GetConnectionString("GameCatalog")
    ?? throw new InvalidOperationException(
        "No se ha encontrado la cadena de conexión GameCatalog.");

builder.Services.AddDbContext<GameCatalogDbContext>(options =>
    options.UseMySQL(connectionString));

builder.Services.Configure<GameCatalog.Backend.Configuracion.BaseDatosOptions>(
    builder.Configuration.GetSection("ConnectionStrings"));

builder.Services.AddScoped<IVideojuegoRepositorio, VideojuegoRepositorioEF>();
builder.Services.AddScoped<IGeneroRepositorio, GeneroRepositorioEF>();
builder.Services.AddScoped<IPlataformaRepositorio, PlataformaRepositorioEF>();
builder.Services.AddScoped<IPublisherRepositorio, PublisherRepositorioEF>();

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

app.UseAuthorization();

app.MapControllers();

app.Run();
