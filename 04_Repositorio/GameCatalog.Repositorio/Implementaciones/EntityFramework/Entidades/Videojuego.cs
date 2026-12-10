namespace GameCatalog.Repositorio.Implementaciones.EntityFramework.Entidades;

public sealed class Videojuego
{
    public int Id { get; set; }

    public int Rank { get; set; }

    public string Name { get; set; } = string.Empty;

    public int? Year { get; set; }

    public decimal NaSales { get; set; }

    public decimal EuSales { get; set; }

    public decimal JpSales { get; set; }

    public decimal OtherSales { get; set; }

    public decimal GlobalSales { get; set; }

    public int GeneroId { get; set; }

    public int PlataformaId { get; set; }

    public int? PublisherId { get; set; }

    public Genero Genero { get; set; } = null!;

    public Plataforma Plataforma { get; set; } = null!;

    public Publisher? Publisher { get; set; }
}