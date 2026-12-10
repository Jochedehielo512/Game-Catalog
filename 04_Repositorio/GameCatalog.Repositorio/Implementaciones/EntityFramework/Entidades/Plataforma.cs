namespace GameCatalog.Repositorio.Implementaciones.EntityFramework.Entidades;

public sealed class Plataforma
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public ICollection<Videojuego> Videojuegos { get; set; } = [];
}