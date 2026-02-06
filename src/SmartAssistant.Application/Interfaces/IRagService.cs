// ============================================================================
// ARCHIVO: src/SmartAssistant.Application/Interfaces/IRagService.cs
// ============================================================================

using System.Threading.Tasks;
using SmartAssistant.Application.DTOs; // Importamos los DTOs que acabamos de crear

namespace SmartAssistant.Application.Interfaces
{
    /// <summary>
    /// INTERFAZ: IRagService
    /// 
    /// Define el contrato para el servicio de RAG (Búsqueda + IA).
    /// </summary>
    public interface IRagService
    {
        /// <summary>
        /// Procesa una pregunta y devuelve una respuesta enriquecida con documentos.
        /// </summary>
        /// <param name="question">La pregunta del usuario (texto).</param>
        /// <returns>Objeto RagResponse con la respuesta y las fuentes.</returns>
        Task<RagResponse> QueryAsync(string question);
    }
}
