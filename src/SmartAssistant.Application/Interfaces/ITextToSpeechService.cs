// ============================================================================
// ARCHIVO: src/SmartAssistant.Application/Interfaces/ITextToSpeechService.cs
// ============================================================================

using System.Threading.Tasks;

namespace SmartAssistant.Application.Interfaces
{
    /// <summary>
    /// INTERFAZ: ITextToSpeechService
    /// 
    /// Contrato para servicios que convierten texto a audio (voz hablada).
    /// </summary>
    public interface ITextToSpeechService
    {
        /// <summary>
        /// Sintetiza un texto y lo convierte en un archivo de audio (mp3/wav).
        /// </summary>
        /// <param name="text">El texto para hablar.</param>
        /// <param name="language">El idioma (ej: "es-ES").</param>
        /// <returns>Un arreglo de bytes (byte[]) que representa el archivo de audio.</returns>
        Task<byte[]> SynthesizeAsync(string text, string language = "es-ES");
    }
}
