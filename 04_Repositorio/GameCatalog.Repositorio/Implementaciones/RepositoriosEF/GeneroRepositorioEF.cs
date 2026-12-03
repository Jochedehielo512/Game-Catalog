using GameCatalog.Modelo.Entidades;
using GameCatalog.Repositorio.Contexto;
using GameCatalog.Repositorio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GameCatalog.Repositorio.Implementaciones.RepositoriosEF
{
    public class GeneroRepositorioEF : IGeneroRepositorio
    {
        private readonly GameCatalogDbContext _context;

        public GeneroRepositorioEF(GameCatalogDbContext context)
        {
            _context = context;
        }

        // Obtiene todos los géneros
        public async Task<List<Genero>> ObtenerTodosAsync()
        {
            return await _context.Generos
                .ToListAsync();
        }

        // Obtiene un género por su ID
        public async Task<Genero?> ObtenerPorIdAsync(int id)
        {
            return await _context.Generos
                .FirstOrDefaultAsync(g => g.Id == id);
        }

        // Obtiene un género por su nombre
        public async Task<Genero?> BuscarPorNombreAsync(string nombre)
        {
            return await _context.Generos
                .FirstOrDefaultAsync(g => g.Name == nombre);
        }

        // Agrega un nuevo género
        public async Task AgregarAsync(Genero genero)
        {
            await _context.Generos.AddAsync(genero);
            await _context.SaveChangesAsync();
        }

        // Elimina un género
        public async Task EliminarAsync(int id)
        {
            var genero = await _context.Generos
                .FirstOrDefaultAsync(g => g.Id == id);

            if (genero != null)
            {
                _context.Generos.Remove(genero);
                await _context.SaveChangesAsync();
            }
        }
    }
}
