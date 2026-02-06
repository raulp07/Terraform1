using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using System.Text;
using System.Text.Json;

namespace SmartAssistant.Infrastructure.Services;

public class SimpleGeminiChatService : IChatCompletionService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _modelId;

    public IReadOnlyDictionary<string, object?> Attributes => new Dictionary<string, object?>();

    public SimpleGeminiChatService(string modelId, string apiKey, HttpClient httpClient)
    {
        _modelId = modelId;
        _apiKey = apiKey;
        _httpClient = httpClient;
    }

    public async Task<IReadOnlyList<ChatMessageContent>> GetChatMessageContentsAsync(
        ChatHistory history,
        PromptExecutionSettings? executionSettings = null,
        Kernel? kernel = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var lastMessage = history.Last().Content;
            var requestUrl = $"https://generativelanguage.googleapis.com/v1beta/models/{_modelId}:generateContent?key={_apiKey}";

            var payload = new
            {
                contents = new[]
                {
                    new { parts = new[] { new { text = lastMessage } } }
                }
            };

            var jsonPayload = JsonSerializer.Serialize(payload);
            var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(requestUrl, content, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync(cancellationToken);
                
                // Manejo específico de errores comunes
                var errorMessage = response.StatusCode switch
                {
                    System.Net.HttpStatusCode.TooManyRequests => "Límite de solicitudes excedido. Espera un minuto e intenta de nuevo.",
                    System.Net.HttpStatusCode.Unauthorized => "API Key inválida o sin permisos.",
                    System.Net.HttpStatusCode.NotFound => $"Modelo '{_modelId}' no encontrado.",
                    _ => $"Error de API: {response.StatusCode}"
                };
                
                Console.WriteLine($"[ERROR] Gemini: {response.StatusCode} - {error}");
                throw new InvalidOperationException(errorMessage);
            }

            var jsonResponse = await response.Content.ReadAsStringAsync(cancellationToken);

            using var doc = JsonDocument.Parse(jsonResponse);
            var text = doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            return new List<ChatMessageContent>
            {
                new ChatMessageContent(AuthorRole.Assistant, text ?? "Sin respuesta")
            };
        }
        catch (InvalidOperationException)
        {
            throw; // Re-lanzar errores de API ya manejados
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[EXCEPTION] SimpleGeminiChatService: {ex.Message}");
            throw new InvalidOperationException($"Error conectando con Gemini: {ex.Message}");
        }
    }

    public IAsyncEnumerable<StreamingChatMessageContent> GetStreamingChatMessageContentsAsync(
        ChatHistory history,
        PromptExecutionSettings? executionSettings = null,
        Kernel? kernel = null,
        CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException("Streaming no implementado.");
    }
}
