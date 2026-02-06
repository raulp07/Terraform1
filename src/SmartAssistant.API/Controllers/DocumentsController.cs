// ============================================================================
// ARCHIVO: src/SmartAssistant.API/Controllers/DocumentsController.cs
// ============================================================================

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartAssistant.Application.Interfaces;
using System.Threading.Tasks;

namespace SmartAssistant.API.Controllers
{
    /// <summary>
    /// CONTROLADOR: DocumentsController
    /// 
    /// Esta es la "puerta de entrada" para subir tus archivos de entrenamiento.
    /// Aquí es donde haces la "ingestación" de la información.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentsController : ControllerBase
    {
        private readonly IDocumentIngestionService _ingestionService;

        public DocumentsController(IDocumentIngestionService ingestionService)
        {
            _ingestionService = ingestionService;
        }

        /// <summary>
        /// Sube un archivo (txt, pdf, etc.) para que la IA lo aprenda.
        /// </summary>
        [HttpPost("upload")]
        public async Task<IActionResult> UploadDocument(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("El archivo está vacío o no fue enviado.");

            // Abrimos el archivo y se lo pasamos al servicio de ingestión
            using var stream = file.OpenReadStream();
            await _ingestionService.IngestDocumentAsync(file.FileName, stream);

            return Ok(new { message = $"Documento '{file.FileName}' procesado e indexado con éxito." });
        }

        /// <summary>
        /// Permite enviar un texto directo sin necesidad de subir un archivo.
        /// </summary>
        [HttpPost("text")]
        public async Task<IActionResult> IngestRawText([FromBody] JsonTextRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Text))
                return BadRequest("El texto no puede estar vacío.");

            await _ingestionService.IngestTextAsync(request.Title ?? "Texto Directo", request.Text);

            return Ok(new { message = "Texto procesado e indexado con éxito." });
        }
    }

    public class JsonTextRequest
    {
        public string? Title { get; set; }
        public string Text { get; set; } = string.Empty;
    }
}
