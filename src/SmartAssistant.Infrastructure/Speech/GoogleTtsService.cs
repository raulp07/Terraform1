// ============================================================================
// ARCHIVO: src/SmartAssistant.Infrastructure/Speech/GoogleTtsService.cs
// ============================================================================

using Google.Cloud.TextToSpeech.V1; // Librería de Google para TTS
using Microsoft.Extensions.Configuration; // Para configuración
using SmartAssistant.Application.Interfaces; // Nuestra interfaz

namespace SmartAssistant.Infrastructure.Speech
{
    /// <summary>
    /// IMPLEMENTACIÓN: GoogleTtsService
    /// 
    /// Usa la API de Google Cloud para convertir texto a voz.
    /// NOTA: Requiere credenciales de Google (JSON) o una API Key válida.
    /// </summary>
    public class GoogleTtsService : ITextToSpeechService
    {
        private readonly TextToSpeechClient _client;

        public GoogleTtsService(IConfiguration config)
        {
            // NOTA PARA PRINCIPIANTES:
            // En un entorno "Real", aquí configuraríamos las credenciales de seguridad.
            // Para este ejemplo local, asumimos que has configurado la variable de entorno
            // GOOGLE_APPLICATION_CREDENTIALS en tu sistema o Docker.
            // O usaremos una instancia por defecto.
            _client = TextToSpeechClient.Create();
        }

        public async Task<byte[]> SynthesizeAsync(string text, string language = "es-ES")
        {
            // Paso 1: Configurar qué texto queremos hablar
            var input = new SynthesisInput { Text = text };

            // Paso 2: Elegir la voz
            var voiceSelection = new VoiceSelectionParams
            {
                LanguageCode = language,
                SsmlGender = SsmlVoiceGender.Female // Voz femenina
            };

            // Paso 3: Configurar el formato del audio (MP3)
            var audioConfig = new AudioConfig
            {
                AudioEncoding = AudioEncoding.Mp3
            };

            // Paso 4: Llamar a Google
            var response = await _client.SynthesizeSpeechAsync(input, voiceSelection, audioConfig);

            // Paso 5: Convertir el resultado a bytes y devolverlo
            return response.AudioContent.ToByteArray();
        }
    }
}
