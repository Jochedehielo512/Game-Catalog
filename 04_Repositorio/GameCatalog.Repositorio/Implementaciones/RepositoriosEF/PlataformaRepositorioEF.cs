using GameCatalog.Modelo.Entidades;
using GameCatalog.Repositorio.Contexto;
using GameCatalog.Repositorio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GameCatalog.Repositorio.Implementaciones.RepositoriosEF
{
    public class PlataformaRepositorioEF : IPlataformaRepositorio
    {
        private readonly GameCatalogDbContext _context;

        public PlataformaRepositorioEF(GameCatalogDbContext context)
        {
            _context = context;
        }

        // Obtiene todas las plataformas
        public async Task<List<Plataforma>> ObtenerTodosAsync()
        {
            return await _context.Plataformas
                .ToListAsync();
        }

        // Obtiene la plataforma por ID
        public async Task<Plataforma?> ObtenerPorIdAsync(int id)
        {
            return await _context.Plataformas
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        // Obtiene la plataforma por su nombre
        public async Task<Plataforma?> BuscarPorNombreAsync(string nombre)
        {
            return await _context.Plataformas
                .FirstOrDefaultAsync(p => p.Name == nombre);
        }

        // Agrega una nueva plataforma
        public async Task AgregarAsync(Plataforma plataforma)
        {
            await _context.Plataformas.AddAsync(plataforma);
            await _context.SaveChangesAsync();
        }

        // Elimina una plataforma
        public async Task EliminarAsync(int id)
        {
            var plataforma = await _context.Plataformas
                .FirstOrDefaultAsync(p => p.Id == id);

            if (plataforma != null)
            {
                _context.Plataformas.Remove(plataforma);
                await _context.SaveChangesAsync();
            }
        }
    }
}
