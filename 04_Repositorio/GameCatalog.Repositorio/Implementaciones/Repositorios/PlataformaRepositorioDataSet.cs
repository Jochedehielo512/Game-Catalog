using System.Data;
using GameCatalog.Modelo.Entidades;
using GameCatalog.Repositorio.Interfaces;

namespace GameCatalog.Repositorio.Implementaciones.Repositorios
{
    public class PlataformaRepositorioDataSet : IPlataformaRepositorio
    {
        private readonly DataTable _plataformas;

        public PlataformaRepositorioDataSet(GameCatalogDataSet catalogo)
        {
            _plataformas = catalogo.Datos.Tables["Plataformas"]!;
        }

        // Obtener todas las plataformas
        public Task<List<Plataforma>> ObtenerTodosAsync()
        {
            List<Plataforma> plataformas = _plataformas
                .AsEnumerable()
                .Select(row => ConvertirPlataforma(row))
                .ToList();

            return Task.FromResult(plataformas);
        }

        // Obtener una plataforma por ID
        public Task<Plataforma?> ObtenerPorIdAsync(int id)
        {
            DataRow? fila = _plataformas.Rows.Find(id);

            if (fila == null)
                return Task.FromResult<Plataforma?>(null);

            return Task.FromResult<Plataforma?>(
                ConvertirPlataforma(fila));
        }

        // Buscar una plataforma por nombre
        public Task<Plataforma?> BuscarPorNombreAsync(string nombre)
        {
            DataRow? fila = _plataformas
                .AsEnumerable()
                .FirstOrDefault(row =>
                    string.Equals(
                        row.Field<string>("Name"),
                        nombre,
                        StringComparison.OrdinalIgnoreCase));

            if (fila == null)
                return Task.FromResult<Plataforma?>(null);

            return Task.FromResult<Plataforma?>(
                ConvertirPlataforma(fila));
        }

        // Agregar una plataforma
        public Task AgregarAsync(Plataforma plataforma)
        {
            int nuevoId = _plataformas
                .AsEnumerable()
                .Select(row => row.Field<int>("Id"))
                .DefaultIfEmpty(0)
                .Max() + 1;

            DataRow nuevaFila = _plataformas.NewRow();

            nuevaFila["Id"] = nuevoId;
            nuevaFila["Name"] = plataforma.Name;

            _plataformas.Rows.Add(nuevaFila);

            plataforma.Id = nuevoId;

            return Task.CompletedTask;
        }

        // Eliminar una plataforma
        public Task EliminarAsync(int id)
        {
            DataRow? fila = _plataformas.Rows.Find(id);

            if (fila == null)
                throw new KeyNotFoundException(
                    $"No se ha encontrado la plataforma con ID {id}.");

            _plataformas.Rows.Remove(fila);

            return Task.CompletedTask;
        }

        // Convertir una fila del DataTable en una entidad Plataforma
        private Plataforma ConvertirPlataforma(DataRow fila)
        {
            return new Plataforma
            {
                Id = fila.Field<int>("Id"),
                Name = fila.Field<string>("Name")!
            };
        }
    }
}
