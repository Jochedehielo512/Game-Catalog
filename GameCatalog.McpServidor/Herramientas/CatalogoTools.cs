using GameCatalog.Repositorio.Interfaces;
using GameCatalog.Repositorio.Modelos;
using ModelContextProtocol.Server;
using System.ComponentModel;

namespace GameCatalog.McpServidor.Herramientas;

[McpServerToolType]
public sealed class CatalogoTools
{
    private readonly ICatalogoConsultas _consultas;

    public CatalogoTools(ICatalogoConsultas consultas)
    {
        _consultas = consultas;
    }

    [McpServerTool]
    [Description("Obtiene los diez videojuegos con mayores ventas globales.")]
    public IReadOnlyList<VideojuegoResumen> ObtenerTop10Videojuegos()
    {
        return _consultas.ObtenerTop10Videojuegos();
    }

    [McpServerTool]
    [Description("Obtiene las ventas globales agrupadas por género.")]
    public IReadOnlyList<VentasPorGenero> ObtenerVentasPorGenero()
    {
        return _consultas.ObtenerVentasPorGenero();
    }

    [McpServerTool]
    [Description("Obtiene el número de videojuegos agrupados por plataforma.")]
    public IReadOnlyList<JuegosPorPlataforma> ObtenerJuegosPorPlataforma()
    {
        return _consultas.ObtenerJuegosPorPlataforma();
    }

    [McpServerTool]
    [Description("Obtiene los diez publishers con mayor número de videojuegos.")]
    public IReadOnlyList<JuegosPorPublisher> ObtenerTop10Publishers()
    {
        return _consultas.ObtenerTop10Publishers();
    }

    [McpServerTool]
    [Description("Obtiene las ventas agrupadas por región.")]
    public VentasPorRegion ObtenerVentasPorRegion()
    {
        return _consultas.ObtenerVentasPorRegion();
    }

    [McpServerTool]
    [Description("Obtiene el número total de videojuegos disponibles.")]
    public int ObtenerTotalVideojuegos()
    {
        return _consultas.ObtenerTotalVideojuegos();
    }
}