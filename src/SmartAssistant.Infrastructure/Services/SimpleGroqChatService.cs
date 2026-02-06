using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using System.Text;
using System.Text.Json;

namespace SmartAssistant.Infrastructure.Services;

/// <summary>
/// SERVICIO: SimpleGroqChatService
/// 
/// Implementación de IChatCompletionService usando la API de Groq.
/// Groq ofrece inferencia gratuita y muy rápida.
/// Modelos disponibles: llama-3.1-8b-instant, llama-3.3-70b-versatile, etc.
/// </summary>
public class SimpleGroqChatService : IChatCompletionService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _modelId;
    private const string GROQ_API_URL = "https://api.groq.com/openai/v1/chat/completions";

    public IReadOnlyDictionary<string, object?> Attributes => new Dictionary<string, object?>();

    public SimpleGroqChatService(string modelId, string apiKey, HttpClient httpClient)
    {
        _modelId = modelId ?? "llama-3.1-8b-instant";
        _apiKey = apiKey ?? throw new ArgumentNullException(nameof(apiKey));
        _httpClient = httpClient;

        _httpClient.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _apiKey);
    }

    public async Task<IReadOnlyList<ChatMessageContent>> GetChatMessageContentsAsync(
        ChatHistory history,
        PromptExecutionSettings? executionSettings = null,
        Kernel? kernel = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var messages = new List<object>();

            foreach (var message in history)
            {
                var role = message.Role.Label.ToLowerInvariant() switch
                {
                    "user" => "user",
                    "assistant" => "assistant",
                    "system" => "system",
                    _ => "user"
                };

                messages.Add(new
                {
                    role = role,
                    content = message.Content
                });
            }

            var requestPayload = new
            {
                model = _modelId,
                messages = messages,
                max_tokens = 1000,
                temperature = 0.7
            };

            var jsonPayload = JsonSerializer.Serialize(requestPayload);
            var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(GROQ_API_URL, content, cancellationToken);

            var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
            Console.WriteLine($"[DEBUG] Groq Response: {responseBody}");

            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = response.StatusCode switch
                {
                    System.Net.HttpStatusCode.TooManyRequests => "Límite de solicitudes excedido. Espera un momento.",
                    System.Net.HttpStatusCode.Unauthorized => "API Key de Groq inválida.",
                    System.Net.HttpStatusCode.NotFound => $"Modelo '{_modelId}' no encontrado en Groq.",
                    _ => $"Error Groq ({response.StatusCode}): {responseBody}"
                };

                Console.WriteLine($"[ERROR] Groq: {errorMessage}");
                throw new InvalidOperationException(errorMessage);
            }

            using var doc = JsonDocument.Parse(responseBody);
            var choice = doc.RootElement.GetProperty("choices")[0];
            var text = choice.GetProperty("message").GetProperty("content").GetString();

            return new List<ChatMessageContent>
            {
                new ChatMessageContent(AuthorRole.Assistant, text ?? "Sin respuesta")
            };
        }
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[EXCEPTION] SimpleGroqChatService: {ex.Message}");
            throw new InvalidOperationException($"Error conectando con Groq: {ex.Message}");
        }
    }

    public IAsyncEnumerable<StreamingChatMessageContent> GetStreamingChatMessageContentsAsync(
        ChatHistory history,
        PromptExecutionSettings? executionSettings = null,
        Kernel? kernel = null,
        CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException("Streaming no implementado para Groq.");
    }
}
