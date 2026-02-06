// ============================================================================
// ARCHIVO: src/SmartAssistant.Application/DTOs/RagResponse.cs
// ============================================================================

using System.Collections.Generic; // Para usar listas (List<T>)

namespace SmartAssistant.Application.DTOs
{
    /// <summary>
    /// DTO: RagResponse
    /// 
    /// DTO significa "Data Transfer Object" (Objeto de Transferencia de Datos).
    /// Es una caja simple que usamos para devolver datos desde el servicio RAG.
    /// No tiene lógica, solo datos.
    /// </summary>
    public class RagResponse
    {
        /// <summary>
        /// La respuesta final generada por la IA.
        /// Ejemplo: "La política de vacaciones son 15 días..."
        /// </summary>
        public string Answer { get; set; } = string.Empty;

        /// <summary>
        /// Lista de nombres de archivos o fuentes que se usaron para generar la respuesta.
        /// Sirve para que el usuario sepa de dónde salió la información.
        /// "List<string>" es como un array dinámico de textos.
        /// "= new();" inicializa la lista vacía para que no sea nula.
        /// </summary>
        public List<string> Sources { get; set; } = new();
    }
}
