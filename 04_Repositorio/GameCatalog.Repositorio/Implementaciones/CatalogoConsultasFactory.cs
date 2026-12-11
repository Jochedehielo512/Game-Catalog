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

    public CatalogoConsultasFactory(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public ICatalogoConsultas Crear(string origenDatos)
    {
        return origenDatos.Trim().ToLowerInvariant() switch
        {
            "dataset" => _serviceProvider
                .GetRequiredService<ConsultasVideojuegos>(),

            "entityframework" or "efcore" => _serviceProvider
                .GetRequiredService<ConsultasEntityFramework>(),

            _ => throw new ArgumentException(
                $"Origen de datos no válido: '{origenDatos}'. " +
                "Valores permitidos: 'DataSet' o 'EntityFramework'.",
                nameof(origenDatos))
        };
    }
}