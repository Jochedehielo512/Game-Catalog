using GameCatalog.Repositorio.Interfaces;
using GameCatalog.Repositorio.Modelos;
using System.Data;

namespace GameCatalog.Repositorio.Implementaciones.Consultas;

public sealed class ConsultasVideojuegos : ICatalogoConsultas
{
    private readonly DataSet _datos;

    public ConsultasVideojuegos(DataSet datos)
    {
        _datos = datos;
    }

    public IReadOnlyList<VideojuegoResumen> ObtenerTop10Videojuegos()
    {
        return _datos.Tables["Videojuegos"]!
            .AsEnumerable()
            .OrderByDescending(videojuego =>
                videojuego.Field<decimal>("GlobalSales"))
            .Take(10)
            .Select(videojuego => new VideojuegoResumen(
                videojuego.Field<string>("Name")!,
                videojuego.Field<decimal>("GlobalSales")))
            .ToList();
    }

    public IReadOnlyList<VentasPorGenero> ObtenerVentasPorGenero()
    {
        DataTable videojuegos = _datos.Tables["Videojuegos"]!;
        DataTable generos = _datos.Tables["Generos"]!;

        return videojuegos
            .AsEnumerable()
            .GroupBy(videojuego => videojuego.Field<int>("GeneroId"))
            .Select(grupo =>
            {
                string nombreGenero = generos
                    .AsEnumerable()
                    .First(genero => genero.Field<int>("Id") == grupo.Key)
                    .Field<string>("Name")!;

                return new VentasPorGenero(
                    nombreGenero,
                    grupo.Sum(videojuego =>
                        videojuego.Field<decimal>("GlobalSales")));
            })
            .OrderByDescending(resultado => resultado.Ventas)
            .ToList();
    }

    public IReadOnlyList<JuegosPorPlataforma> ObtenerJuegosPorPlataforma()
    {
        DataTable videojuegos = _datos.Tables["Videojuegos"]!;
        DataTable plataformas = _datos.Tables["Plataformas"]!;

        return videojuegos
            .AsEnumerable()
            .GroupBy(videojuego => videojuego.Field<int>("PlataformaId"))
            .Select(grupo =>
            {
                string nombrePlataforma = plataformas
                    .AsEnumerable()
                    .First(plataforma =>
                        plataforma.Field<int>("Id") == grupo.Key)
                    .Field<string>("Name")!;

                return new JuegosPorPlataforma(
                    nombrePlataforma,
                    grupo.Count());
            })
            .OrderByDescending(resultado => resultado.Cantidad)
            .ToList();
    }

    public IReadOnlyList<JuegosPorPublisher> ObtenerTop10Publishers()
    {
        DataTable videojuegos = _datos.Tables["Videojuegos"]!;
        DataTable publishers = _datos.Tables["Publishers"]!;

        return videojuegos
            .AsEnumerable()
            .Where(videojuego => !videojuego.IsNull("PublisherId"))
            .GroupBy(videojuego => videojuego.Field<int>("PublisherId"))
            .Select(grupo =>
            {
                string nombrePublisher = publishers
                    .AsEnumerable()
                    .First(publisher =>
                        publisher.Field<int>("Id") == grupo.Key)
                    .Field<string>("Name")!;

                return new JuegosPorPublisher(
                    nombrePublisher,
                    grupo.Count());
            })
            .OrderByDescending(resultado => resultado.Cantidad)
            .Take(10)
            .ToList();
    }

    public VentasPorRegion ObtenerVentasPorRegion()
    {
        IEnumerable<DataRow> videojuegos =
            _datos.Tables["Videojuegos"]!.AsEnumerable();

        return new VentasPorRegion(
            videojuegos.Sum(videojuego =>
                videojuego.Field<decimal>("NaSales")),
            videojuegos.Sum(videojuego =>
                videojuego.Field<decimal>("EuSales")),
            videojuegos.Sum(videojuego =>
                videojuego.Field<decimal>("JpSales")),
            videojuegos.Sum(videojuego =>
                videojuego.Field<decimal>("OtherSales")));
    }

    public int ObtenerTotalVideojuegos()
    {
        return _datos.Tables["Videojuegos"]!.Rows.Count;
    }
}