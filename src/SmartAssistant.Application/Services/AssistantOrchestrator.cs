// ============================================================================
// ARCHIVO: src/SmartAssistant.Application/Services/AssistantOrchestrator.cs
// ============================================================================

using Microsoft.Extensions.Logging;
using SmartAssistant.Application.DTOs;
using SmartAssistant.Application.Interfaces;
using System;
using System.IO;
using System.Threading.Tasks;

namespace SmartAssistant.Application.Services
{
    /// <summary>
    /// SERVICIO: AssistantOrchestrator
    /// 
    /// Este es el "Director de Orquesta". Coordina todos los instrumentos (servicios)
    /// para crear una sinfonía (respuesta completa).
    /// </summary>
    public class AssistantOrchestrator
    {
        private readonly ISpeechToTextService _sttService; // Oído (Escuchar)
        private readonly IRagService _ragService;         // Cerebro (Pensar)
        private readonly ITextToSpeechService _ttsService; // Boca (Hablar)
        private readonly ICacheService _cacheService;     // Memoria (Recordar)
        private readonly ILogger<AssistantOrchestrator> _logger; // Bitácora (Escribir logs)

        public AssistantOrchestrator(
            ISpeechToTextService sttService,
            IRagService ragService,
            ITextToSpeechService ttsService,
            ICacheService cacheService,
            ILogger<AssistantOrchestrator> logger)
        {
            _sttService = sttService;
            _ragService = ragService;
            _ttsService = ttsService;
            _cacheService = cacheService;
            _logger = logger;
        }

        public async Task<VoiceQueryResponse> ProcessVoiceQueryAsync(Stream audioStream)
        {
            // PASO 1: Escuchar (STT)
            _logger.LogInformation("🎙️ Escuchando audio...");
            var transcription = await _sttService.TranscribeAsync(audioStream);

            if (string.IsNullOrWhiteSpace(transcription))
            {
                return new VoiceQueryResponse { Answer = "No pude escuchar nada." };
            }
            _logger.LogInformation($"📝 Transcripción: {transcription}");

            // PASO 2: Verificar Memoria (Cache)
            var cacheKey = _cacheService.GenerateKey(transcription);
            var cachedResponse = await _cacheService.GetAsync<RagResponse>(cacheKey);

            RagResponse ragResponse;

            if (cachedResponse != null)
            {
                _logger.LogInformation("🧠 ¡Lo recuerdo! Respuesta desde Cache.");
                ragResponse = cachedResponse;
            }
            else
            {
                // PASO 3: Pensar (RAG)
                _logger.LogInformation("🤔 Pensando respuesta...");
                ragResponse = await _ragService.QueryAsync(transcription);

                // Guardar en memoria para la próxima
                await _cacheService.SetAsync(cacheKey, ragResponse);
            }

            // PASO 4: Hablar (TTS)
            _logger.LogInformation("🗣️ Generando voz...");
            // Si la respuesta es muy larga, solo hablamos los primeros 200 caracteres para ahorrar
            var textToSpeak = ragResponse.Answer.Length > 500
                ? ragResponse.Answer.Substring(0, 500) + "..."
                : ragResponse.Answer;

            var audioBytes = await _ttsService.SynthesizeAsync(textToSpeak);

            // Devolver todo junto
            return new VoiceQueryResponse
            {
                Transcription = transcription,
                Answer = ragResponse.Answer,
                Sources = ragResponse.Sources,
                AudioBase64 = Convert.ToBase64String(audioBytes),
                WasCached = cachedResponse != null
            };
        }
    }
}
