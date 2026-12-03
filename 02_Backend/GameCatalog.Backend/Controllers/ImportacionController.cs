using GameCatalog.Repositorio.Implementaciones.ImportadoresEF;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace GameCatalog.Backend.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ImportacionController : ControllerBase
    {
        private readonly ImportadorCsvEF _importador;

        public ImportacionController(ImportadorCsvEF importador)
        {
            _importador = importador;
        }

        [HttpPost("videojuegos")]
        public async Task<IActionResult> ImportarVideojuegos()
        {
            try
            {
                string rutaCsv = Path.GetFullPath(
                    Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "..",
                        "..",
                        "Datos",
                        "Dataset",
                        "vgsales.csv"));

                rutaCsv = Path.GetFullPath(rutaCsv);

                int cantidad = await _importador.ImportarAsync(rutaCsv);

                return Ok(new
                {
                    mensaje = "Importación completada correctamente.",
                    videojuegosImportados = cantidad
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    mensaje = "No se pudo completar la importación.",
                    detalle = ex.Message
                });
            }
        }
    }
}
