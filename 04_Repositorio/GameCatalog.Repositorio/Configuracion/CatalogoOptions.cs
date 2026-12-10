namespace GameCatalog.Repositorio.Configuracion;

public sealed class CatalogoOptions
{
    public const string SectionName = "Catalogo";

    public string OrigenDatos { get; set; } = "DataSet";

    public string ConnectionStringName { get; set; } = "GameCatalog";

    public string RutaCsv { get; set; } = "Datos/Dataset/vgsales.csv";
}