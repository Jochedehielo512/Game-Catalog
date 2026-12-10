using GameCatalog.Repositorio.Implementaciones;
using GameCatalog.Repositorio.Modelos;
using ModelContextProtocol.Server;
using System.ComponentModel;

namespace GameCatalog.McpServidor.Herramientas;

[McpServerToolType]
public sealed class CatalogoTools
{
    private readonly CatalogoConsultasFactory _fabrica;

    public CatalogoTools(CatalogoConsultasFactory fabrica)
    {
        _fabrica = fabrica;
    }

    [McpServerTool]
    [Description("Obtiene los diez videojuegos con mayores ventas globales.")]
    public IReadOnlyList<VideojuegoResumen> ObtenerTop10Videojuegos(
        string origenDatos)
    {
        return _fabrica.Crear(origenDatos)
            .ObtenerTop10Videojuegos();
    }

    [McpServerTool]
    [Description("Obtiene las ventas globales agrupadas por género.")]
    public IReadOnlyList<VentasPorGenero> ObtenerVentasPorGenero(
        string origenDatos)
    {
        return _fabrica.Crear(origenDatos)
            .ObtenerVentasPorGenero();
    }

    [McpServerTool]
    [Description("Obtiene el número de videojuegos agrupados por plataforma.")]
    public IReadOnlyList<JuegosPorPlataforma> ObtenerJuegosPorPlataforma(
        string origenDatos)
    {
        return _fabrica.Crear(origenDatos)
            .ObtenerJuegosPorPlataforma();
    }

    [McpServerTool]
    [Description("Obtiene los diez publishers con mayor número de videojuegos.")]
    public IReadOnlyList<JuegosPorPublisher> ObtenerTop10Publishers(
        string origenDatos)
    {
        return _fabrica.Crear(origenDatos)
            .ObtenerTop10Publishers();
    }

    [McpServerTool]
    [Description("Obtiene las ventas agrupadas por región.")]
    public VentasPorRegion ObtenerVentasPorRegion(
        string origenDatos)
    {
        return _fabrica.Crear(origenDatos)
            .ObtenerVentasPorRegion();
    }

    [McpServerTool]
    [Description("Obtiene el número total de videojuegos disponibles.")]
    public int ObtenerTotalVideojuegos(string origenDatos)
    {
        return _fabrica.Crear(origenDatos)
            .ObtenerTotalVideojuegos();
    }
}