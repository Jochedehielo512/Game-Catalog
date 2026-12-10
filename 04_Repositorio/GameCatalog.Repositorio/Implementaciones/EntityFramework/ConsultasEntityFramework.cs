using GameCatalog.Repositorio.Interfaces;
using GameCatalog.Repositorio.Modelos;
using Microsoft.EntityFrameworkCore;

namespace GameCatalog.Repositorio.Implementaciones.EntityFramework;

public sealed class ConsultasEntityFramework : ICatalogoConsultas
{
    private readonly GameCatalog.Repositorio.Contexto.GameCatalogDbContext _contexto;

    public ConsultasEntityFramework(
        GameCatalog.Repositorio.Contexto.GameCatalogDbContext contexto)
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
        var videojuegos = _contexto.Videojuegos
            .AsNoTracking()
            .Select(videojuego => new
            {
                videojuego.GeneroId,
                videojuego.GlobalSales
            })
            .ToList();

        var generos = _contexto.Generos
            .AsNoTracking()
            .Select(genero => new
            {
                genero.Id,
                genero.Name
            })
            .ToList();

        return videojuegos
            .Join(
                generos,
                videojuego => videojuego.GeneroId,
                genero => genero.Id,
                (videojuego, genero) => new
                {
                    genero.Name,
                    videojuego.GlobalSales
                })
            .GroupBy(dato => dato.Name)
            .Select(grupo => new VentasPorGenero(
                grupo.Key,
                grupo.Sum(dato => dato.GlobalSales)))
            .OrderByDescending(resultado => resultado.Ventas)
            .ToList();
    }

    public IReadOnlyList<JuegosPorPlataforma> ObtenerJuegosPorPlataforma()
    {
        var plataformaIds = _contexto.Videojuegos
            .AsNoTracking()
            .Select(videojuego => videojuego.PlataformaId)
            .ToList();

        var plataformas = _contexto.Plataformas
            .AsNoTracking()
            .Select(plataforma => new
            {
                plataforma.Id,
                plataforma.Name
            })
            .ToList();

        return plataformaIds
            .Join(
                plataformas,
                plataformaId => plataformaId,
                plataforma => plataforma.Id,
                (_, plataforma) => plataforma.Name)
            .GroupBy(nombre => nombre)
            .Select(grupo => new JuegosPorPlataforma(
                grupo.Key,
                grupo.Count()))
            .OrderByDescending(resultado => resultado.Cantidad)
            .ToList();
    }

    public IReadOnlyList<JuegosPorPublisher> ObtenerTop10Publishers()
    {
        var publisherIds = _contexto.Videojuegos
            .AsNoTracking()
            .Select(videojuego => videojuego.PublisherId)
            .ToList();

        var publishers = _contexto.Publishers
            .AsNoTracking()
            .Select(publisher => new
            {
                publisher.Id,
                publisher.Name
            })
            .ToList();

        return publisherIds
            .Where(publisherId => publisherId.HasValue)
            .Select(publisherId => publisherId!.Value)
            .Join(
                publishers,
                publisherId => publisherId,
                publisher => publisher.Id,
                (_, publisher) => publisher.Name)
            .GroupBy(nombre => nombre)
            .Select(grupo => new JuegosPorPublisher(
                grupo.Key,
                grupo.Count()))
            .OrderByDescending(resultado => resultado.Cantidad)
            .Take(10)
            .ToList();
    }

    public VentasPorRegion ObtenerVentasPorRegion()
    {
        var ventas = _contexto.Videojuegos
            .AsNoTracking()
            .Select(videojuego => new
            {
                videojuego.NaSales,
                videojuego.EuSales,
                videojuego.JpSales,
                videojuego.OtherSales
            })
            .ToList();

        return new VentasPorRegion(
            ventas.Sum(videojuego => videojuego.NaSales),
            ventas.Sum(videojuego => videojuego.EuSales),
            ventas.Sum(videojuego => videojuego.JpSales),
            ventas.Sum(videojuego => videojuego.OtherSales));
    }

    public int ObtenerTotalVideojuegos()
    {
        return _contexto.Videojuegos.Count();
    }
}