using GameCatalog.McpServidor.Herramientas;
using GameCatalog.Repositorio.Configuracion;
using GameCatalog.Repositorio.Implementaciones;
using GameCatalog.Repositorio.Implementaciones.Consultas;
using GameCatalog.Repositorio.Implementaciones.EntityFramework;
using GameCatalog.Repositorio.Implementaciones.ImportadoresEF;
using GameCatalog.Repositorio.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Data;

WebApplicationBuilder builder =
    WebApplication.CreateBuilder(args);

// Registrar y validar la configuración.
builder.Services
    .AddOptions<CatalogoOptions>()
    .Bind(builder.Configuration.GetSection(
        CatalogoOptions.SectionName))
    .Validate(
        options =>
            options.OrigenDatos.Trim().Equals(
                "DataSet",
                StringComparison.OrdinalIgnoreCase) ||
            options.OrigenDatos.Trim().Equals(
                "EntityFramework",
                StringComparison.OrdinalIgnoreCase) ||
            options.OrigenDatos.Trim().Equals(
                "EfCore",
                StringComparison.OrdinalIgnoreCase),
        "OrigenDatos debe ser 'DataSet', 'EntityFramework' o 'EfCore'.")
    .ValidateOnStart();

// Registrar los servicios del DataSet.
builder.Services.AddSingleton<GameCatalogDataSet>();
builder.Services.AddSingleton<ImportadorCsv>();

builder.Services.AddSingleton<DataSet>(serviceProvider =>
{
    GameCatalogDataSet catalogo = serviceProvider
        .GetRequiredService<GameCatalogDataSet>();

    return catalogo.Datos;
});

builder.Services.AddSingleton<ConsultasVideojuegos>();

// Configurar EF Core y MySQL.
builder.Services.AddDbContext<
    GameCatalog.Repositorio.Contexto.GameCatalogDbContext>(
    (serviceProvider, options) =>
    {
        CatalogoOptions catalogoOptions = serviceProvider
            .GetRequiredService<IOptions<CatalogoOptions>>()
            .Value;

        string connectionString =
            builder.Configuration.GetConnectionString(
                catalogoOptions.ConnectionStringName)
            ?? throw new InvalidOperationException(
                "No se encontró la cadena de conexión.");

        options.UseMySQL(connectionString);
    });

builder.Services.AddScoped<ConsultasEntityFramework>();
builder.Services.AddScoped<ImportadorCsvEF>();

// Registrar la fábrica y seleccionar la implementación.
builder.Services.AddScoped<CatalogoConsultasFactory>();

builder.Services.AddScoped<ICatalogoConsultas>(
    serviceProvider =>
    {
        CatalogoConsultasFactory factory = serviceProvider
            .GetRequiredService<CatalogoConsultasFactory>();

        return factory.Crear();
    });

// Configurar el servidor MCP.
builder.Services
    .AddMcpServer()
    .WithHttpTransport()
    .WithToolsFromAssembly();

builder.Services.AddScoped<CatalogoTools>();

WebApplication app = builder.Build();

// Cargar el CSV cuando el origen sea DataSet.
using (IServiceScope scope = app.Services.CreateScope())
{
    CatalogoOptions catalogoOptions = scope.ServiceProvider
        .GetRequiredService<IOptions<CatalogoOptions>>()
        .Value;

    if (catalogoOptions.OrigenDatos.Equals(
        "DataSet",
        StringComparison.OrdinalIgnoreCase))
    {
        GameCatalogDataSet catalogo = scope.ServiceProvider
            .GetRequiredService<GameCatalogDataSet>();

        ImportadorCsv importador = scope.ServiceProvider
            .GetRequiredService<ImportadorCsv>();

        string rutaCsv = Path.Combine(
            AppContext.BaseDirectory,
            catalogoOptions.RutaCsv);

        importador.CargarDesdeCsv(rutaCsv, catalogo);

        Console.WriteLine(
            $"Datos cargados desde CSV: {rutaCsv}");
    }
    else if (catalogoOptions.OrigenDatos.Equals(
    "EntityFramework",
    StringComparison.OrdinalIgnoreCase))
    {
        GameCatalog.Repositorio.Contexto.GameCatalogDbContext contexto =
            scope.ServiceProvider.GetRequiredService<
                GameCatalog.Repositorio.Contexto.GameCatalogDbContext>();

        await contexto.Database.MigrateAsync();

        if (!await contexto.Videojuegos.AnyAsync())
        {
            ImportadorCsvEF importador = scope.ServiceProvider
                .GetRequiredService<ImportadorCsvEF>();

            string rutaCsv = Path.Combine(
                AppContext.BaseDirectory,
                catalogoOptions.RutaCsv);

            int importados = await importador.ImportarAsync(rutaCsv);

            Console.WriteLine(
                $"Videojuegos importados en MySQL: {importados}");
        }
    }
}

// Exponer MCP y arrancar el servidor.
app.MapMcp("/mcp");

app.Run();