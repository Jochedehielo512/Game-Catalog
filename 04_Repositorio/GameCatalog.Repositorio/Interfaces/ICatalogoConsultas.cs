using GameCatalog.Repositorio.Modelos;

namespace GameCatalog.Repositorio.Interfaces;

public interface ICatalogoConsultas
{
    IReadOnlyList<VideojuegoResumen> ObtenerTop10Videojuegos();

    IReadOnlyList<VentasPorGenero> ObtenerVentasPorGenero();

    IReadOnlyList<JuegosPorPlataforma> ObtenerJuegosPorPlataforma();

    IReadOnlyList<JuegosPorPublisher> ObtenerTop10Publishers();

    VentasPorRegion ObtenerVentasPorRegion();

    int ObtenerTotalVideojuegos();
}