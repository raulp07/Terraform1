// ============================================================================
// ARCHIVO: src/SmartAssistant.Infrastructure/RAG/DocumentIngestionService.cs
// ============================================================================

using Microsoft.SemanticKernel.Embeddings;
using SmartAssistant.Application.Interfaces;
using SmartAssistant.Domain.Entities;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace SmartAssistant.Infrastructure.RAG
{
    /// <summary>
    /// IMPLEMENTACIÓN: DocumentIngestionService
    /// 
    /// Este servicio se encarga de:
    /// 1. Leer el archivo o texto.
    /// 2. Convertir el texto en "números" (Vectores) usando IA.
    /// 3. Guardar todo en la base de datos de vectores.
    /// </summary>
    public class DocumentIngestionService : IDocumentIngestionService
    {
        private readonly IVectorStore _vectorStore;
        private readonly ITextEmbeddingGenerationService _embeddingService;

        public DocumentIngestionService(IVectorStore vectorStore, ITextEmbeddingGenerationService embeddingService)
        {
            _vectorStore = vectorStore;
            _embeddingService = embeddingService;
        }

        public async Task IngestDocumentAsync(string fileName, Stream content)
        {
            // Paso 1: Leer el contenido del archivo y convertirlo a texto
            // Usamos un StreamReader para leer el "río de bytes" como palabras
            using var reader = new StreamReader(content, Encoding.UTF8);
            string text = await reader.ReadToEndAsync();

            await IngestTextAsync(fileName, text);
        }

        public async Task IngestTextAsync(string fileName, string text)
        {
            // Paso 2: Crear el objeto Documento
            var document = new Document
            {
                FileName = fileName,
                Content = text,
                Status = "Processed"
            };

            // Paso 3: GENERAR EL VECTOR (Embedding)
            // Aquí es donde la IA analiza el texto y lo convierte en una lista de números
            // que representan su significado.
            var embedding = await _embeddingService.GenerateEmbeddingAsync(text);

            // Paso 4: Guardar el documento y su vector en el almacén
            // .ToArray() convierte la memoria elástica en una lista fija de números
            await _vectorStore.SaveAsync(document, embedding.ToArray());
        }
    }
}
