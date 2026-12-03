using GameCatalog.Modelo.Entidades;
using GameCatalog.Repositorio.Contexto;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.FileIO;
using System.Globalization;

namespace GameCatalog.Repositorio.Implementaciones.ImportadoresEF
{
    public class ImportadorCsvEF
    {
        private readonly GameCatalogDbContext _context;

        public ImportadorCsvEF(GameCatalogDbContext context)
        {
            _context = context;
        }

        public async Task<int> ImportarAsync(string rutaCsv)
        {
            if (!File.Exists(rutaCsv))
            {
                throw new FileNotFoundException(
                    "No se ha encontrado el archivo CSV.", rutaCsv);
            }

            // Evitar importar dos veces el mismo dataset.
            if (await _context.Videojuegos.AnyAsync())
            {
                throw new InvalidOperationException(
                    "La base de datos ya contiene videojuegos. " +
                    "No se realizará la importación.");
            }

            var generos = new Dictionary<string, Genero>();
            var plataformas = new Dictionary<string, Plataforma>();
            var publishers = new Dictionary<string, Publisher>();

            var videojuegos = new List<Videojuego>();

            using var parser = new TextFieldParser(rutaCsv);

            parser.TextFieldType = FieldType.Delimited;
            parser.SetDelimiters(",");
            parser.HasFieldsEnclosedInQuotes = true;
            parser.TrimWhiteSpace = true;

            // Saltar encabezados.
            parser.ReadFields();

            while (!parser.EndOfData)
            {
                var campos = parser.ReadFields();

                if (campos == null || campos.Length < 11)
                    continue;

                string nombre = campos[1];
                string plataformaNombre = campos[2];
                string generoNombre = campos[4];
                string publisherNombre = campos[5];

                if (!generos.TryGetValue(generoNombre, out var genero))
                {
                    genero = new Genero { Name = generoNombre };
                    generos.Add(generoNombre, genero);
                }

                if (!plataformas.TryGetValue(plataformaNombre, out var plataforma))
                {
                    plataforma = new Plataforma { Name = plataformaNombre };
                    plataformas.Add(plataformaNombre, plataforma);
                }

                Publisher? publisher = null;

                if (!string.IsNullOrWhiteSpace(publisherNombre))
                {
                    if (!publishers.TryGetValue(publisherNombre, out publisher))
                    {
                        publisher = new Publisher { Name = publisherNombre };
                        publishers.Add(publisherNombre, publisher);
                    }
                }

                int? year = int.TryParse(campos[3], out int anio)
                    ? anio
                    : null;

                videojuegos.Add(new Videojuego
                {
                    Rank = int.Parse(campos[0], CultureInfo.InvariantCulture),
                    Name = nombre,
                    Year = year,
                    NaSales = decimal.Parse(campos[6], CultureInfo.InvariantCulture),
                    EuSales = decimal.Parse(campos[7], CultureInfo.InvariantCulture),
                    JpSales = decimal.Parse(campos[8], CultureInfo.InvariantCulture),
                    OtherSales = decimal.Parse(campos[9], CultureInfo.InvariantCulture),
                    GlobalSales = decimal.Parse(campos[10], CultureInfo.InvariantCulture),

                    Genero = genero,
                    Plataforma = plataforma,
                    Publisher = publisher
                });
            }

            // Guardar todo el grafo de entidades mediante EF Core.
            await _context.Videojuegos.AddRangeAsync(videojuegos);

            await _context.SaveChangesAsync();

            return videojuegos.Count;
        }
    }
}
