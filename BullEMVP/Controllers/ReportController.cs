using BulleMVP.Models;
using BullEMVP.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BullEMVP.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReporteController : ControllerBase
    {
        private readonly BulleContext _context;
        private readonly BlobService _blobService;
        private readonly VisionService _visionService;
        private readonly WeatherService _weatherService;

        public ReporteController(BulleContext context, BlobService blobService, VisionService visionService, WeatherService weatherService)
        {
            _context = context;
            _blobService = blobService;
            _visionService = visionService;
            _weatherService = weatherService;
        }

        [Consumes("multipart/form-data")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [HttpPost]
        public async Task<IActionResult> Post([FromForm] string robotId, [FromForm] double latitud, [FromForm] double longitud, [FromForm] IFormFile imagen)
        {
            // 1. Subir imagen a Blob Storage
            var imagenUrl = await _blobService.UploadImageAsync(imagen);

            // 2. Analizar imagen con Computer Vision
            var nivelComedero = await _visionService.AnalyzeFoodLevelAsync(imagenUrl);

            // 3. Obtener clima
            var (temperatura, descripcion, humedad, ciudad) = await _weatherService.GetWeatherAsync(latitud, longitud);

            // 4. Guardar todo en Azure SQL
            var reporte = new Reporte
            {
                RobotId = robotId,
                Timestamp = DateTime.UtcNow,
                Latitud = latitud,
                Longitud = longitud,
                NivelComedero = nivelComedero,
                ImagenUrl = imagenUrl,
                Temperatura = temperatura,
                ClimaDescripcion = descripcion,
                Humedad = humedad,
                Ciudad = ciudad
            };

            _context.Report.Add(reporte);
            await _context.SaveChangesAsync();

            return Ok(reporte);
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var reportes = await _context.Report.ToListAsync();
            return Ok(reportes);
        }
    }
}