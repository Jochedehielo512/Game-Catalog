using GameCatalog.Modelo.Entidades;
using GameCatalog.Repositorio.Interfaces;
using GameCatalog.Backend.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace GameCatalog.Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VideojuegosController : ControllerBase
    {
        private static VideojuegoDto ConvertirADto(GameCatalog.Modelo.Entidades.Videojuego v)
        {
            return new VideojuegoDto
            {
                Id = v.Id,
                Rank = v.Rank,
                Name = v.Name,
                Year = v.Year,
                NaSales = v.NaSales,
                EuSales = v.EuSales,
                JpSales = v.JpSales,
                OtherSales = v.OtherSales,
                GlobalSales = v.GlobalSales,
                Genero = v.Genero.Name,
                Plataforma = v.Plataforma.Name,
                Publisher = v.Publisher?.Name
            };
        }

        private readonly IVideojuegoRepositorio _repositorio;

        public VideojuegosController(IVideojuegoRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        [HttpGet]
        public async Task<ActionResult<List<VideojuegoDto>>> ObtenerTodos()
        {
            var videojuegos = await _repositorio.ObtenerTodosAsync();

            var videojuegosDto = videojuegos
                .Select(v => ConvertirADto(v))
                .ToList();

            return Ok(videojuegosDto);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<VideojuegoDto>> ObtenerPorId(int id)
        {
            var videojuego = await _repositorio.ObtenerPorIdAsync(id);

            if (videojuego == null)
            {
                return NotFound(new
                {
                    mensaje = $"No se encontró ningún videojuego con el ID {id}."
                });
            }

            return Ok(ConvertirADto(videojuego));
        }

        [HttpGet("buscar")]
        public async Task<ActionResult<List<VideojuegoDto>>> BuscarPorNombre([FromQuery] string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                return BadRequest(new
                {
                    mensaje = "Debes indicar un nombre para realizar la búsqueda."
                });
            }

            var videojuegos = await _repositorio.BuscarPorNombreAsync(nombre);

            var videojuegosDto = videojuegos
                .Select(v => ConvertirADto(v))
                .ToList();

            return Ok(videojuegosDto);
        }

        [HttpGet("genero/{genero}")]
        public async Task<ActionResult<List<VideojuegoDto>>> BuscarPorGenero(string genero)
        {
            var videojuegos = await _repositorio.BuscarPorGeneroAsync(genero);

            var videojuegosDto = videojuegos
                .Select(v => ConvertirADto(v))
                .ToList();

            return Ok(videojuegosDto);
        }

        [HttpGet("plataforma/{plataforma}")]
        public async Task<ActionResult<List<VideojuegoDto>>> BuscarPorPlataforma(string plataforma)
        {
            var videojuegos = await _repositorio.BuscarPorPlataformaAsync(plataforma);

            var videojuegosDto = videojuegos
                .Select(v => ConvertirADto(v))
                .ToList();

            return Ok(videojuegosDto);
        }

        [HttpGet("publisher/{publisher}")]
        public async Task<ActionResult<List<VideojuegoDto>>> BuscarPorPublisher(string publisher)
        {
            var videojuegos = await _repositorio.BuscarPorPublisherAsync(publisher);

            var videojuegosDto = videojuegos
                .Select(v => ConvertirADto(v))
                .ToList();

            return Ok(videojuegosDto);
        }

        [HttpPost]
        public async Task<ActionResult<Videojuego>> Agregar([FromBody] Videojuego videojuego)
        {
            await _repositorio.AgregarAsync(videojuego);

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = videojuego.Id },
                videojuego);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] Videojuego videojuego)
        {
            if (id != videojuego.Id)
            {
                return BadRequest(new
                {
                    mensaje = "El ID de la URL no coincide con el ID del videojuego."
                });
            }

            var existente = await _repositorio.ObtenerPorIdAsync(id);

            if (existente == null)
            {
                return NotFound(new
                {
                    mensaje = $"No se encontró ningún videojuego con el ID {id}."
                });
            }

            await _repositorio.ActualizarAsync(videojuego);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var videojuego = await _repositorio.ObtenerPorIdAsync(id);

            if (videojuego == null)
            {
                return NotFound(new
                {
                    mensaje = $"No se encontró ningún videojuego con el ID {id}."
                });
            }

            await _repositorio.EliminarAsync(id);

            return NoContent();
        }

    }
}
