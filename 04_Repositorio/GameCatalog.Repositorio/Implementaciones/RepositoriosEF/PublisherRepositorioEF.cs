using GameCatalog.Modelo.Entidades;
using GameCatalog.Repositorio.Contexto;
using GameCatalog.Repositorio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GameCatalog.Repositorio.Implementaciones.RepositoriosEF
{
    public class PublisherRepositorioEF : IPublisherRepositorio
    {
        private readonly GameCatalogDbContext _context;

        public PublisherRepositorioEF(GameCatalogDbContext context)
        {
            _context = context;
        }

        // Obtiene todos los publishers
        public async Task<List<Publisher>> ObtenerTodosAsync()
        {
            return await _context.Publishers
                .ToListAsync();
        }

        // Obtiene un publishers por ID
        public async Task<Publisher?> ObtenerPorIdAsync(int id)
        {
            return await _context.Publishers
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        // Obtiene un publisher por nombre
        public async Task<Publisher?> BuscarPorNombreAsync(string nombre)
        {
            return await _context.Publishers
                .FirstOrDefaultAsync(p => p.Name == nombre);
        }

        // Agrega un nuevo publisher
        public async Task AgregarAsync(Publisher publisher)
        {
            await _context.Publishers.AddAsync(publisher);
            await _context.SaveChangesAsync();
        }

        //Elimina un publisher
        public async Task EliminarAsync(int id)
        {
            var publisher = await _context.Publishers
                .FirstOrDefaultAsync(p => p.Id == id);

            if (publisher != null)
            {
                _context.Publishers.Remove(publisher);
                await _context.SaveChangesAsync();
            }
        }
    }
}
