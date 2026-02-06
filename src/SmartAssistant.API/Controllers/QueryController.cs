// ============================================================================
// ARCHIVO: src/SmartAssistant.API/Controllers/QueryController.cs
// ============================================================================

using Microsoft.AspNetCore.Mvc; // Librería base para crear APIs
using SmartAssistant.Application.DTOs;
using SmartAssistant.Application.Services;
using SmartAssistant.Application.Interfaces;

namespace SmartAssistant.API.Controllers
{
    /// <summary>
    /// CONTROLADOR: QueryController
    /// 
    /// Aquí exponemos nuestra app al mundo exterior a través de HTTP.
    /// Es como la ventanilla de atención al cliente.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")] // La ruta será: http://localhost:8080/api/query
    public class QueryController : ControllerBase
    {
        private readonly AssistantOrchestrator _orchestrator;
        private readonly IRagService _ragService;

        public QueryController(AssistantOrchestrator orchestrator, IRagService ragService)
        {
            _orchestrator = orchestrator;
            _ragService = ragService;
        }

        /// <summary>
        /// Endpoint para preguntas de texto simple.
        /// POST /api/query/text
        /// </summary>
        [HttpPost("text")]
        public async Task<ActionResult<RagResponse>> AskText([FromBody] TextQueryRequest request)
        {
            try 
            {
                if (string.IsNullOrWhiteSpace(request.Question))
                    return BadRequest("La pregunta no puede estar vacía.");

                var response = await _ragService.QueryAsync(request.Question);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.ToString());
            }
        }

        /// <summary>
        /// Endpoint para preguntas de voz (archivos de audio).
        /// POST /api/query/voice
        /// </summary>
        [HttpPost("voice")]
        public async Task<ActionResult<VoiceQueryResponse>> AskVoice(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Debes subir un archivo de audio.");

            // Abrimos el archivo como un stream (flujo) y se lo pasamos al orquestador
            using var stream = file.OpenReadStream();
            
            var response = await _orchestrator.ProcessVoiceQueryAsync(stream);
            return Ok(response);
        }
    }

    // Clase auxiliar para recibir el JSON { "question": "..." }
    public class TextQueryRequest
    {
        public string Question { get; set; } = string.Empty;
    }
}
