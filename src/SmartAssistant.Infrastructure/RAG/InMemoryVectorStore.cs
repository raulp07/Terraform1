// ============================================================================
// ARCHIVO: src/SmartAssistant.Infrastructure/RAG/InMemoryVectorStore.cs
// ============================================================================

using System;
using System.Collections.Concurrent; // Para listas seguras en multi-hilo
using System.Linq;
using SmartAssistant.Application.Interfaces;
using SmartAssistant.Domain.Entities;

namespace SmartAssistant.Infrastructure.RAG
{
    /// <summary>
    /// IMPLEMENTACIÓN: InMemoryVectorStore (Para Pruebas Locales)
    /// 
    /// En lugar de usar una base de datos compleja (como Qdrant o Pinecone),
    /// guardaremos todo en la memoria RAM de la computadora.
    /// 
    /// VENTAJAS: Súper rápido y fácil de entender.
    /// DESVENTAJAS: Si reinicias la app, pierdes todo.
    /// </summary>
    public class InMemoryVectorStore : IVectorStore
    {
        // "ConcurrentDictionary" es como un diccionario seguro para que varios usuarios
        // escriban al mismo tiempo sin romper nada.
        // Guardamos: ID del documento -> (Documento, Vector)
        private readonly ConcurrentDictionary<Guid, (Document Doc, float[] Vector)> _store = new();

        public Task SaveAsync(Document document, float[] vector)
        {
            // Guardamos el documento y su vector en la memoria
            _store[document.Id] = (document, vector);
            
            // Task.CompletedTask significa "ya terminé", porque guardar en memoria es instantáneo
            return Task.CompletedTask;
        }

        public Task<List<SearchResult>> SearchAsync(ReadOnlyMemory<float> queryVector, int topK = 3, float minScore = 0.7f)
        {
            // Convertimos la memoria a un Array normal para facilitar cálculos
            var queryArray = queryVector.ToArray();

            // LINQ (Language Integrated Query) es muy poderoso para filtrar listas.
            var results = _store.Values
                .Select(item => new 
                {
                    Item = item,
                    // Calculamos la "Similitud Coseno" (Cosine Similarity)
                    // Es una fórmula matemática para ver qué tan parecidos son dos vectores.
                    Similarity = CosineSimilarity(queryArray, item.Vector)
                })
                .Where(x => x.Similarity >= minScore) // Filtramos los que no se parecen suficiente
                .OrderByDescending(x => x.Similarity) // Ordenamos del más parecido al menos parecido
                .Take(topK) // Tomamos solo los 'topK' mejores (ej: 3)
                .Select(x => new SearchResult
                {
                    Content = x.Item.Doc.Content,
                    SourceDocument = x.Item.Doc.FileName,
                    Score = x.Similarity
                })
                .ToList();

            return Task.FromResult(results);
        }

        // FÓRMULA MATEMÁTICA: Similitud Coseno
        // No te preocupes mucho por esto si eres principiante.
        // Básicamente devuelve 1.0 si son idénticos y 0.0 si son totalmente diferentes.
        private float CosineSimilarity(float[] vectorA, float[] vectorB)
        {
            // nos aseguramos que tengan la misma longitud
            if (vectorA.Length != vectorB.Length) return 0.0f;

            float dotProduct = 0.0f;  // Producto punto
            float magnitudeA = 0.0f;  // Magnitud de A
            float magnitudeB = 0.0f;  // Magnitud de B

            for (int i = 0; i < vectorA.Length; i++)
            {
                dotProduct += vectorA[i] * vectorB[i];
                magnitudeA += vectorA[i] * vectorA[i];
                magnitudeB += vectorB[i] * vectorB[i];
            }

            // Math.Sqrt es Raíz Cuadrada
            return dotProduct / ((float)Math.Sqrt(magnitudeA) * (float)Math.Sqrt(magnitudeB));
        }

        // === MÉTODOS PARA DEBUG ===
        
        public List<Document> GetAllDocuments()
        {
            return _store.Values.Select(v => v.Doc).ToList();
        }

        public void Clear()
        {
            _store.Clear();
        }
    }
}
