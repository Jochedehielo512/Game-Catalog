using GameCatalog.Repositorio.Configuracion;
using GameCatalog.Repositorio.Interfaces;
using GameCatalog.Repositorio.Implementaciones.Consultas;
using GameCatalog.Repositorio.Implementaciones.EntityFramework;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace GameCatalog.Repositorio.Implementaciones;

public sealed class CatalogoConsultasFactory
{
    private readonly IServiceProvider _serviceProvider;
    private readonly CatalogoOptions _options;

    public CatalogoConsultasFactory(
        IServiceProvider serviceProvider,
        IOptions<CatalogoOptions> options)
    {
        _serviceProvider = serviceProvider;
        _options = options.Value;
    }

    public ICatalogoConsultas Crear()
    {
        return _options.OrigenDatos.Trim().ToLowerInvariant() switch
        {
            "dataset" => _serviceProvider
                .GetRequiredService<ConsultasVideojuegos>(),

            "entityframework" => _serviceProvider
                .GetRequiredService<ConsultasEntityFramework>(),

            "efcore" => _serviceProvider
                .GetRequiredService<ConsultasEntityFramework>(),

            _ => throw new InvalidOperationException(
                $"Origen de datos no válido: '{_options.OrigenDatos}'. " +
                "Valores permitidos: 'DataSet' o 'EntityFramework'.")
        };
    }
}