// ============================================================================
// ARCHIVO: src/SmartAssistant.Application/Interfaces/ISpeechToTextService.cs
// ============================================================================

using System.IO;  // Para trabajar con Streams (flujos de datos de archivos)
using System.Threading.Tasks;

namespace SmartAssistant.Application.Interfaces
{
    /// <summary>
    /// INTERFAZ: ISpeechToTextService
    /// 
    /// Define cómo debe comportarse cualquier servicio que convierta voz a texto.
    /// Puede ser implementado con Whisper, Azure Speech, Google Cloud, etc.
    /// </summary>
    public interface ISpeechToTextService
    {
        /// <summary>
        /// Recibe un audio y devuelve el texto transcrito.
        /// </summary>
        /// <param name="audioStream">El archivo de audio en memoria (como un río de bytes).</param>
        /// <param name="language">El código del idioma (ej: "es" para español).</param>
        /// <returns>El texto que se escuchó en el audio.</returns>
        Task<string> TranscribeAsync(Stream audioStream, string language = "es");
    }
}
