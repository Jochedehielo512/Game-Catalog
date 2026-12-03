using System.Data;
using GameCatalog.Modelo.Entidades;
using GameCatalog.Repositorio.Interfaces;

namespace GameCatalog.Repositorio.Implementaciones.Repositorios
{
    public class GeneroRepositorioDataSet : IGeneroRepositorio
    {
        private readonly DataTable _generos;

        public GeneroRepositorioDataSet(GameCatalogDataSet catalogo)
        {
            _generos = catalogo.Datos.Tables["Generos"]!;
        }

        // Obtener todos los géneros
        public Task<List<Genero>> ObtenerTodosAsync()
        {
            List<Genero> generos = _generos
                .AsEnumerable()
                .Select(row => ConvertirGenero(row))
                .ToList();

            return Task.FromResult(generos);
        }

        // Obtener un género por ID
        public Task<Genero?> ObtenerPorIdAsync(int id)
        {
            DataRow? fila = _generos.Rows.Find(id);

            if (fila == null)
            {
                return Task.FromResult<Genero?>(null);
            }

            return Task.FromResult<Genero?>(ConvertirGenero(fila));
        }

        // Buscar un género por nombre
        public Task<Genero?> BuscarPorNombreAsync(string nombre)
        {
            DataRow? fila = _generos
                .AsEnumerable()
                .FirstOrDefault(row =>
                    string.Equals(
                        row.Field<string>("Name"),
                        nombre,
                        StringComparison.OrdinalIgnoreCase));

            if (fila == null)
            {
                return Task.FromResult<Genero?>(null);
            }

            return Task.FromResult<Genero?>(ConvertirGenero(fila));
        }

        // Agregar un género
        public Task AgregarAsync(Genero genero)
        {
            int nuevoId = _generos.AsEnumerable()
                .Select(row => row.Field<int>("Id"))
                .DefaultIfEmpty(0)
                .Max() + 1;

            DataRow nuevaFila = _generos.NewRow();

            nuevaFila["Id"] = nuevoId;
            nuevaFila["Name"] = genero.Name;

            _generos.Rows.Add(nuevaFila);

            genero.Id = nuevoId;

            return Task.CompletedTask;
        }

        // Eliminar un género
        public Task EliminarAsync(int id)
        {
            DataRow? fila = _generos.Rows.Find(id);

            if (fila == null)
            {
                throw new KeyNotFoundException(
                    $"No se ha encontrado el género con ID {id}.");
            }

            _generos.Rows.Remove(fila);

            return Task.CompletedTask;
        }

        // Convertir DataRow en entidad Genero
        private Genero ConvertirGenero(DataRow fila)
        {
            return new Genero
            {
                Id = fila.Field<int>("Id"),
                Name = fila.Field<string>("Name")!
            };
        }
    }
}
