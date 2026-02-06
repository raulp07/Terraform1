// ============================================================================
// ARCHIVO: src/SmartAssistant.Application/DTOs/VoiceQueryResponse.cs
// ============================================================================

using System.Collections.Generic;

namespace SmartAssistant.Application.DTOs
{
    // Respuesta completa para consultas de voz
    public class VoiceQueryResponse
    {
        public string Transcription { get; set; } = string.Empty; // Texto reconocido
        public string Answer { get; set; } = string.Empty; // Respuesta de IA
        public List<string> Sources { get; set; } = new(); // Fuentes
        public string AudioBase64 { get; set; } = string.Empty; // Audio de respuesta
        public bool WasCached { get; set; } // ¿Vino del cache?
    }
}
