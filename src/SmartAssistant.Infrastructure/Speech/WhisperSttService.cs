// ============================================================================
// ARCHIVO: src/SmartAssistant.Infrastructure/Speech/WhisperSttService.cs
// ============================================================================

using System.Net.Http;
using System.Net.Http.Json; // Para leer JSON de la respuesta HTTP
using Microsoft.Extensions.Configuration; // Para leer appsettings.json
using SmartAssistant.Application.Interfaces; // Nuestra interfaz

namespace SmartAssistant.Infrastructure.Speech
{
    /// <summary>
    /// IMPLEMENTACIÓN: WhisperSttService
    /// 
    /// Usa el servicio Whisper de OpenAI (o una versión local en Docker) para transcribir audio.
    /// </summary>
    public class WhisperSttService : ISpeechToTextService
    {
        private readonly HttpClient _httpClient;
        private readonly string _whisperApiUrl;

        // Constructor
        public WhisperSttService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            // Busca la URL en la configuración. Si no existe, usa localhost:9000 por defecto.
            _whisperApiUrl = config["Whisper:ApiUrl"] ?? "http://localhost:9000";
        }

        public async Task<string> TranscribeAsync(Stream audioStream, string language = "es")
        {
            // Creamos un "formulario" virtual para enviar el archivo
            using var content = new MultipartFormDataContent();
            
            // Agregamos el stream del audio, llamándolo "file", con nombre "audio.wav"
            content.Add(new StreamContent(audioStream), "file", "audio.wav");
            
            // Agregamos el idioma
            content.Add(new StringContent(language), "language");

            // Enviamos la petición POST
            var response = await _httpClient.PostAsync($"{_whisperApiUrl}/v1/audio/transcriptions", content);
            
            // Verifica que la respuesta sea exitosa (código 200). Si no, lanza un error.
            response.EnsureSuccessStatusCode();

            // Convierte el JSON recibido a nuestro objeto C#
            var result = await response.Content.ReadFromJsonAsync<WhisperResponse>();
            
            return result?.Text ?? string.Empty;
        }
    }

    /// <summary>
    /// Clase interna para mapear la respuesta JSON de Whisper.
    /// Whisper devuelve algo como: { "text": "Hola mundo" }
    /// </summary>
    public class WhisperResponse
    {
        public string Text { get; set; } = string.Empty;
    }
}
