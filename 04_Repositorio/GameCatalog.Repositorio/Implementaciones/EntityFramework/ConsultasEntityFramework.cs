using GameCatalog.Repositorio.Interfaces;
using GameCatalog.Repositorio.Modelos;
using Microsoft.EntityFrameworkCore;

namespace GameCatalog.Repositorio.Implementaciones.EntityFramework;

public sealed class ConsultasEntityFramework : ICatalogoConsultas
{
    private readonly GameCatalogDbContext _contexto;

    public ConsultasEntityFramework(GameCatalogDbContext contexto)
    {
        _contexto = contexto;
    }

    public IReadOnlyList<VideojuegoResumen> ObtenerTop10Videojuegos()
    {
        return _contexto.Videojuegos
            .AsNoTracking()
            .OrderByDescending(videojuego => videojuego.GlobalSales)
            .Take(10)
            .Select(videojuego => new VideojuegoResumen(
                videojuego.Name,
                videojuego.GlobalSales))
            .ToList();
    }

    public IReadOnlyList<VentasPorGenero> ObtenerVentasPorGenero()
    {
        return _contexto.Videojuegos
            .AsNoTracking()
            .GroupBy(videojuego => videojuego.Genero.Name)
            .Select(grupo => new VentasPorGenero(
                grupo.Key,
                grupo.Sum(videojuego => videojuego.GlobalSales)))
            .OrderByDescending(resultado => resultado.Ventas)
            .ToList();
    }

    public IReadOnlyList<JuegosPorPlataforma> ObtenerJuegosPorPlataforma()
    {
        return _contexto.Videojuegos
            .AsNoTracking()
            .GroupBy(videojuego => videojuego.Plataforma.Name)
            .Select(grupo => new JuegosPorPlataforma(
                grupo.Key,
                grupo.Count()))
            .OrderByDescending(resultado => resultado.Cantidad)
            .ToList();
    }

    public IReadOnlyList<JuegosPorPublisher> ObtenerTop10Publishers()
    {
        return _contexto.Videojuegos
            .AsNoTracking()
            .Where(videojuego => videojuego.Publisher != null)
            .GroupBy(videojuego => videojuego.Publisher!.Name)
            .Select(grupo => new JuegosPorPublisher(
                grupo.Key,
                grupo.Count()))
            .OrderByDescending(resultado => resultado.Cantidad)
            .Take(10)
            .ToList();
    }

    public VentasPorRegion ObtenerVentasPorRegion()
    {
        return new VentasPorRegion(
            _contexto.Videojuegos.Sum(videojuego => videojuego.NaSales),
            _contexto.Videojuegos.Sum(videojuego => videojuego.EuSales),
            _contexto.Videojuegos.Sum(videojuego => videojuego.JpSales),
            _contexto.Videojuegos.Sum(videojuego => videojuego.OtherSales));
    }

    public int ObtenerTotalVideojuegos()
    {
        return _contexto.Videojuegos.Count();
    }
}