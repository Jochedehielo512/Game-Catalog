
using System.Data;
using GameCatalog.Modelo.Entidades;
using GameCatalog.Repositorio.Interfaces;

namespace GameCatalog.Repositorio.Implementaciones.Repositorios
{
    public class PublisherRepositorioDataSet : IPublisherRepositorio
    {
        private readonly DataTable _publishers;

        public PublisherRepositorioDataSet(GameCatalogDataSet catalogo)
        {
            _publishers = catalogo.Datos.Tables["Publishers"]!;
        }

        // Obtener todos los publishers
        public Task<List<Publisher>> ObtenerTodosAsync()
        {
            List<Publisher> publishers = _publishers
                .AsEnumerable()
                .Select(row => ConvertirPublisher(row))
                .ToList();

            return Task.FromResult(publishers);
        }

        // Obtener un publisher por ID
        public Task<Publisher?> ObtenerPorIdAsync(int id)
        {
            DataRow? fila = _publishers.Rows.Find(id);

            if (fila == null)
                return Task.FromResult<Publisher?>(null);

            return Task.FromResult<Publisher?>(
                ConvertirPublisher(fila));
        }

        // Buscar un publisher por nombre
        public Task<Publisher?> BuscarPorNombreAsync(string nombre)
        {
            DataRow? fila = _publishers
                .AsEnumerable()
                .FirstOrDefault(row =>
                    string.Equals(
                        row.Field<string>("Name"),
                        nombre,
                        StringComparison.OrdinalIgnoreCase));

            if (fila == null)
                return Task.FromResult<Publisher?>(null);

            return Task.FromResult<Publisher?>(
                ConvertirPublisher(fila));
        }

        // Agregar un publisher
        public Task AgregarAsync(Publisher publisher)
        {
            int nuevoId = _publishers
                .AsEnumerable()
                .Select(row => row.Field<int>("Id"))
                .DefaultIfEmpty(0)
                .Max() + 1;

            DataRow nuevaFila = _publishers.NewRow();

            nuevaFila["Id"] = nuevoId;
            nuevaFila["Name"] = publisher.Name;

            _publishers.Rows.Add(nuevaFila);

            publisher.Id = nuevoId;

            return Task.CompletedTask;
        }

        // Eliminar un publisher
        public Task EliminarAsync(int id)
        {
            DataRow? fila = _publishers.Rows.Find(id);

            if (fila == null)
                throw new KeyNotFoundException(
                    $"No se ha encontrado el publisher con ID {id}.");

            _publishers.Rows.Remove(fila);

            return Task.CompletedTask;
        }

        // Convertir una fila del DataTable en una entidad Publisher
        private Publisher ConvertirPublisher(DataRow fila)
        {
            return new Publisher
            {
                Id = fila.Field<int>("Id"),
                Name = fila.Field<string>("Name")!
            };
        }
    }
}
