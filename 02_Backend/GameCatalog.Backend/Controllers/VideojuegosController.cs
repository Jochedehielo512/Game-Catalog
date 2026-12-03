using GameCatalog.Modelo.Entidades;
using GameCatalog.Repositorio.Interfaces;
using GameCatalog.Backend.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace GameCatalog.Backend.Controllers
{
    [Authorize]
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
        private readonly IGeneroRepositorio _generoRepositorio;
        private readonly IPlataformaRepositorio _plataformaRepositorio;
        private readonly IPublisherRepositorio _publisherRepositorio;

        public VideojuegosController(
            IVideojuegoRepositorio repositorio,
            IGeneroRepositorio generoRepositorio,
            IPlataformaRepositorio plataformaRepositorio,
            IPublisherRepositorio publisherRepositorio)
        {
            _repositorio = repositorio;
            _generoRepositorio = generoRepositorio;
            _plataformaRepositorio = plataformaRepositorio;
            _publisherRepositorio = publisherRepositorio;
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
        public async Task<ActionResult<VideojuegoDto>> Agregar(
            [FromBody] VideojuegoEntradaDto dto)
        {
            if (await _generoRepositorio.ObtenerPorIdAsync(dto.GeneroId) == null)
            {
                return BadRequest(new
                {
                    mensaje = $"No existe ningún género con el ID {dto.GeneroId}."
                });
            }

            if (await _plataformaRepositorio.ObtenerPorIdAsync(dto.PlataformaId) == null)
            {
                return BadRequest(new
                {
                    mensaje = $"No existe ninguna plataforma con el ID {dto.PlataformaId}."
                });
            }

            if (dto.PublisherId.HasValue &&
                await _publisherRepositorio.ObtenerPorIdAsync(dto.PublisherId.Value) == null)
            {
                return BadRequest(new
                {
                    mensaje = $"No existe ningún publisher con el ID {dto.PublisherId.Value}."
                });
            }

            var videojuego = new Videojuego
            {
                Rank = dto.Rank,
                Name = dto.Name,
                Year = dto.Year,
                NaSales = dto.NaSales,
                EuSales = dto.EuSales,
                JpSales = dto.JpSales,
                OtherSales = dto.OtherSales,
                GlobalSales = dto.GlobalSales,
                GeneroId = dto.GeneroId,
                PlataformaId = dto.PlataformaId,
                PublisherId = dto.PublisherId
            };

            await _repositorio.AgregarAsync(videojuego);

            var videojuegoCreado = await _repositorio.ObtenerPorIdAsync(videojuego.Id);

            if (videojuegoCreado == null)
                return StatusCode(500, new { mensaje = "No se pudo recuperar el videojuego creado." });

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = videojuegoCreado.Id },
                ConvertirADto(videojuegoCreado));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(
            int id, [FromBody] VideojuegoEntradaDto dto)
        {
            var existente = await _repositorio.ObtenerPorIdAsync(id);

            if (existente == null)
                return NotFound(new { mensaje = $"No se encontró ningún videojuego con el ID {id}." });
            
            if (await _generoRepositorio.ObtenerPorIdAsync(dto.GeneroId) == null)
            {
                return BadRequest(new
                {
                    mensaje = $"No existe ningún género con el ID {dto.GeneroId}."
                });
            }

            if (await _plataformaRepositorio.ObtenerPorIdAsync(dto.PlataformaId) == null)
            {
                return BadRequest(new
                {
                    mensaje = $"No existe ninguna plataforma con el ID {dto.PlataformaId}."
                });
            }

            if (dto.PublisherId.HasValue &&
                await _publisherRepositorio.ObtenerPorIdAsync(dto.PublisherId.Value) == null)
            {
                return BadRequest(new
                {
                    mensaje = $"No existe ningún publisher con el ID {dto.PublisherId.Value}."
                });
            }

            existente.Rank = dto.Rank;
            existente.Name = dto.Name;
            existente.Year = dto.Year;
            existente.NaSales = dto.NaSales;
            existente.EuSales = dto.EuSales;
            existente.JpSales = dto.JpSales;
            existente.OtherSales = dto.OtherSales;
            existente.GlobalSales = dto.GlobalSales;
            existente.GeneroId = dto.GeneroId;
            existente.PlataformaId = dto.PlataformaId;
            existente.PublisherId = dto.PublisherId;

            await _repositorio.ActualizarAsync(existente);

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
