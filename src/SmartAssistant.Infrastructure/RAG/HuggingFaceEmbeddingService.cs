// ============================================================================
// ARCHIVO: src/SmartAssistant.Infrastructure/RAG/HuggingFaceEmbeddingService.cs
// ============================================================================
// SERVICIO DE EMBEDDINGS: HuggingFace Inference API (GRATUITO)
// ============================================================================

using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Embeddings;

namespace SmartAssistant.Infrastructure.RAG
{
    /// <summary>
    /// IMPLEMENTACIÓN: HuggingFaceEmbeddingService
    /// 
    /// Convierte texto en vectores numéricos usando la API gratuita de HuggingFace.
    /// </summary>
    public class HuggingFaceEmbeddingService : ITextEmbeddingGenerationService
    {
        private readonly HttpClient _httpClient;
        private readonly string _modelId;

        public HuggingFaceEmbeddingService(
            string? apiToken = null, 
            string modelId = "sentence-transformers/all-MiniLM-L6-v2",
            HttpClient? httpClient = null)
        {
            _modelId = modelId;
            _httpClient = httpClient ?? new HttpClient();

            // Agregar token si se proporciona
            if (!string.IsNullOrEmpty(apiToken))
            {
                _httpClient.DefaultRequestHeaders.Authorization = 
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiToken);
            }

            _httpClient.BaseAddress = new Uri("https://api-inference.huggingface.co/");
        }

        public IReadOnlyDictionary<string, object?> Attributes => new Dictionary<string, object?>
        {
            ["ModelId"] = _modelId
        };

        public async Task<IList<ReadOnlyMemory<float>>> GenerateEmbeddingsAsync(
            IList<string> data, 
            Kernel? kernel = null, 
            CancellationToken cancellationToken = default)
        {
            var embeddings = new List<ReadOnlyMemory<float>>();

            foreach (var text in data)
            {
                cancellationToken.ThrowIfCancellationRequested();

                try
                {
                    var embedding = await GenerateEmbeddingAsync(text, cancellationToken);
                    embeddings.Add(embedding);
                }
                catch (Exception)
                {
                    // En caso de error, devolver vector de ceros (fallback)
                    embeddings.Add(new float[384]);
                }
            }

            return embeddings;
        }

        private async Task<ReadOnlyMemory<float>> GenerateEmbeddingAsync(
            string text, 
            CancellationToken cancellationToken)
        {
            // Preparar el payload para HuggingFace
            var requestBody = new
            {
                inputs = text.Length > 512 ? text.Substring(0, 512) : text,
                options = new { wait_for_model = true }
            };

            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Hacer la llamada a la API
            var response = await _httpClient.PostAsync(
                $"models/{_modelId}",
                content,
                cancellationToken);

            // Si el modelo está cargándose, esperar y reintentar
            if (response.StatusCode == System.Net.HttpStatusCode.UnprocessableEntity)
            {
                await Task.Delay(2000, cancellationToken);
                response = await _httpClient.PostAsync(
                    $"models/{_modelId}",
                    content,
                    cancellationToken);
            }

            response.EnsureSuccessStatusCode();

            // Parsear respuesta
            var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
            
            using var doc = JsonDocument.Parse(responseJson);
            var root = doc.RootElement;

            if (root.ValueKind == JsonValueKind.Array)
            {
                var innerArray = root[0];
                if (innerArray.ValueKind == JsonValueKind.Array)
                {
                    return ParseJsonArray(innerArray);
                }
            }

            throw new InvalidOperationException("Formato de respuesta inesperado de HuggingFace");
        }

        private static ReadOnlyMemory<float> ParseJsonArray(JsonElement element)
        {
            var floats = new float[element.GetArrayLength()];
            var index = 0;

            foreach (var item in element.EnumerateArray())
            {
                floats[index++] = item.GetSingle();
            }

            return new ReadOnlyMemory<float>(floats);
        }
    }
}
