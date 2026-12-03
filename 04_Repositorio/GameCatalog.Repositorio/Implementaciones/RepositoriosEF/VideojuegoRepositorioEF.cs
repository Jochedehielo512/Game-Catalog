using GameCatalog.Modelo.Entidades;
using GameCatalog.Repositorio.Contexto;
using GameCatalog.Repositorio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GameCatalog.Repositorio.Implementaciones.RepositoriosEF
{
    public class VideojuegoRepositorioEF : IVideojuegoRepositorio
    {
        private readonly GameCatalogDbContext _context;

        public VideojuegoRepositorioEF(GameCatalogDbContext context)
        {
            _context = context;
        }

        // Recupera todos los videojuegos y sus relaciones
        public async Task<List<Videojuego>> ObtenerTodosAsync()
        {
            return await _context.Videojuegos
                .Include(v => v.Genero)
                .Include(v => v.Plataforma)
                .Include(v => v.Publisher)
                .ToListAsync();
        }

        // Busca un videojuego por su identificador
        public async Task<Videojuego?> ObtenerPorIdAsync(int id)
        {
            return await _context.Videojuegos
                .Include(v => v.Genero)
                .Include(v => v.Plataforma)
                .Include(v => v.Publisher)
                .FirstOrDefaultAsync(v => v.Id == id);
        }

        // Busca coincidencias en el nombre
        public async Task<List<Videojuego>> BuscarPorNombreAsync(string nombre)
        {
            return await _context.Videojuegos
                .Include(v => v.Genero)
                .Include(v => v.Plataforma)
                .Include(v => v.Publisher)
                .Where(v => v.Name.Contains(nombre))
                .ToListAsync();
        }

        // Filtra por nombre de género
        public async Task<List<Videojuego>> BuscarPorGeneroAsync(string genero)
        {
            return await _context.Videojuegos
                .Include(v => v.Genero)
                .Include(v => v.Plataforma)
                .Include(v => v.Publisher)
                .Where(v => v.Genero.Name == genero)
                .ToListAsync();
        }

        // Filtra por nombre de plataforma
        public async Task<List<Videojuego>> BuscarPorPlataformaAsync(string plataforma)
        {
            return await _context.Videojuegos
                .Include(v => v.Genero)
                .Include(v => v.Plataforma)
                .Include(v => v.Publisher)
                .Where(v => v.Plataforma.Name == plataforma)
                .ToListAsync();
        }

        // Filtra por nombre de publisher
        public async Task<List<Videojuego>> BuscarPorPublisherAsync(string publisher)
        {
            return await _context.Videojuegos
                .Include(v => v.Genero)
                .Include(v => v.Plataforma)
                .Include(v => v.Publisher)
                .Where(v => v.Publisher != null && v.Publisher.Name == publisher)
                .ToListAsync();
        }

        // Agrega un videojuego
        public async Task AgregarAsync(Videojuego videojuego)
        {
            await _context.Videojuegos.AddAsync(videojuego);
            await _context.SaveChangesAsync();
        }

        // Actualiza un videojuego
        public async Task ActualizarAsync(Videojuego videojuego)
        {
            _context.Videojuegos.Update(videojuego);
            await _context.SaveChangesAsync();
        }

        // Elimina un videojuego
        public async Task EliminarAsync(int id)
        {
            var videojuego = await _context.Videojuegos
                .FirstOrDefaultAsync(v => v.Id == id);

            if (videojuego != null)
            {
                _context.Videojuegos.Remove(videojuego);
                await _context.SaveChangesAsync();
            }
        }


    }
}
