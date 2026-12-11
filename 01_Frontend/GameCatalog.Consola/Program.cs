using GameCatalog.Repositorio.Configuracion;
using GameCatalog.Repositorio.Implementaciones;
using GameCatalog.Repositorio.Implementaciones.Consultas;
using GameCatalog.Repositorio.Implementaciones.EntityFramework;
using GameCatalog.Repositorio.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using GameCatalog.Repositorio.Modelos;

HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

builder.Services
    .AddOptions<CatalogoOptions>()
    .Bind(builder.Configuration.GetSection(CatalogoOptions.SectionName))
    .Validate(options =>
        options.OrigenDatos.Equals(
            "DataSet",
            StringComparison.OrdinalIgnoreCase) ||
        options.OrigenDatos.Equals(
            "EntityFramework",
            StringComparison.OrdinalIgnoreCase) ||
        options.OrigenDatos.Equals(
            "EfCore",
            StringComparison.OrdinalIgnoreCase),
        "El origen de datos debe ser 'DataSet' o 'EntityFramework'.")
    .ValidateOnStart();

builder.Services.AddSingleton<GameCatalogDataSet>();
builder.Services.AddSingleton<System.Data.DataSet>(serviceProvider =>
    serviceProvider.GetRequiredService<GameCatalogDataSet>().Datos);
builder.Services.AddSingleton<ImportadorCsv>();

builder.Services.AddSingleton<ConsultasVideojuegos>();

builder.Services.AddDbContext<
    GameCatalog.Repositorio.Contexto.GameCatalogDbContext>(
    (serviceProvider, options) =>
{
    CatalogoOptions catalogoOptions = serviceProvider
        .GetRequiredService<IOptions<CatalogoOptions>>()
        .Value;

    string connectionString = builder.Configuration
        .GetConnectionString(catalogoOptions.ConnectionStringName)
        ?? throw new InvalidOperationException(
            $"No se encontró la cadena de conexión " +
            $"'{catalogoOptions.ConnectionStringName}'.");

    options.UseMySQL(connectionString);
});

builder.Services.AddScoped<ConsultasEntityFramework>();
builder.Services.AddScoped<CatalogoConsultasFactory>();

using IHost host = builder.Build();

using IServiceScope scope = host.Services.CreateScope();

CatalogoOptions options = scope.ServiceProvider
    .GetRequiredService<IOptions<CatalogoOptions>>()
    .Value;

if (options.OrigenDatos.Equals(
        "DataSet",
        StringComparison.OrdinalIgnoreCase))
{
    GameCatalogDataSet catalogo = scope.ServiceProvider
        .GetRequiredService<GameCatalogDataSet>();

    ImportadorCsv importador = scope.ServiceProvider
        .GetRequiredService<ImportadorCsv>();

    string rutaCsv = Path.Combine(
        AppContext.BaseDirectory,
        options.RutaCsv.Replace(
            '/',
            Path.DirectorySeparatorChar));

    importador.CargarDesdeCsv(rutaCsv, catalogo);
}

CatalogoConsultasFactory factory = scope.ServiceProvider
    .GetRequiredService<CatalogoConsultasFactory>();

ICatalogoConsultas consultas = factory.Crear(options.OrigenDatos);

IReadOnlyList<VideojuegoResumen> resultadoTop10 =
    consultas.ObtenerTop10Videojuegos();

foreach (VideojuegoResumen videojuego in resultadoTop10)
{
    Console.WriteLine(
        $"{videojuego.Nombre} - " +
        $"{videojuego.VentasGlobales:N2} millones");
}

IReadOnlyList<VentasPorGenero> ventasPorGenero =
    consultas.ObtenerVentasPorGenero();

foreach (VentasPorGenero genero in ventasPorGenero)
{
    Console.WriteLine(
        $"{genero.Genero}: {genero.Ventas:N2} millones");
}

IReadOnlyList<JuegosPorPlataforma> juegosPorPlataforma =
    consultas.ObtenerJuegosPorPlataforma();

foreach (JuegosPorPlataforma plataforma in juegosPorPlataforma)
{
    Console.WriteLine(
        $"{plataforma.Plataforma}: " +
        $"{plataforma.Cantidad} videojuegos");
}