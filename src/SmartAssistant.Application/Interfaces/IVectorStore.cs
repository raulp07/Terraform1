// ============================================================================
// ARCHIVO: src/SmartAssistant.Application/Interfaces/IVectorStore.cs
// ============================================================================

using System.Collections.Generic;
using System.Threading.Tasks;
using SmartAssistant.Domain.Entities;

namespace SmartAssistant.Application.Interfaces
{
    /// <summary>
    /// INTERFAZ: IVectorStore
    /// 
    /// Define cómo guardamos y buscamos "Vectores".
    /// 
    /// ¿QUÉ ES UN VECTOR?
    /// Es una lista de números que representa el SIGNIFICADO de un texto.
    /// Texto: "Perro" -> Vector: [0.1, 0.5, 0.9, ...]
    /// Texto: "Canino" -> Vector: [0.12, 0.51, 0.88, ...] (Muy parecido)
    /// Texto: "Avión" -> Vector: [0.9, 0.1, 0.0, ...] (Muy diferente)
    /// </summary>
    public interface IVectorStore
    {
        // Guardar un documento con su vector
        Task SaveAsync(Document document, float[] vector);

        // Buscar documentos parecidos a un vector de búsqueda
        // Retorna una lista de "SearchResult"
        Task<List<SearchResult>> SearchAsync(ReadOnlyMemory<float> queryVector, int topK = 3, float minScore = 0.7f);
    }

    // Clase simple para devolver resultados
    public class SearchResult
    {
        public string Content { get; set; } = string.Empty; // El texto encontrado
        public string SourceDocument { get; set; } = string.Empty; // Nombre del archivo
        public float Score { get; set; } // Qué tan parecido es (0.0 a 1.0)
    }
}
