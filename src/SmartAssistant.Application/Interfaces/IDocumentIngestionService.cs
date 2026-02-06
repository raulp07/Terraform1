// ============================================================================
// ARCHIVO: src/SmartAssistant.Application/Interfaces/IDocumentIngestionService.cs
// ============================================================================

using System.IO;
using System.Threading.Tasks;

namespace SmartAssistant.Application.Interfaces
{
    /// <summary>
    /// INTERFAZ: IDocumentIngestionService
    /// 
    /// Esta interfaz define el "contrato" para meter información al sistema.
    /// Es como la entrada de una biblioteca: recibe los libros y los pone en los estantes.
    /// </summary>
    public interface IDocumentIngestionService
    {
        /// <summary>
        /// Procesa un archivo, extrae su texto, crea vectores y lo guarda.
        /// </summary>
        /// <param name="fileName">Nombre del archivo (ej: "manual.txt")</param>
        /// <param name="content">El contenido del archivo como un flujo de datos</param>
        Task IngestDocumentAsync(string fileName, Stream content);

        /// <summary>
        /// Versión simple que recibe texto directo.
        /// </summary>
        Task IngestTextAsync(string fileName, string text);
    }
}
