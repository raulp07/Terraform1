using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using System.Text;
using System.Text.Json;

namespace SmartAssistant.Infrastructure.Services;

/// <summary>
/// SERVICIO: SimpleOpenAIChatService
/// 
/// Implementación de IChatCompletionService usando la API de OpenAI (ChatGPT).
/// Soporta modelos como gpt-4o, gpt-4, gpt-3.5-turbo.
/// </summary>
public class SimpleOpenAIChatService : IChatCompletionService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _modelId;

    public IReadOnlyDictionary<string, object?> Attributes => new Dictionary<string, object?>();

    public SimpleOpenAIChatService(string modelId, string apiKey, HttpClient httpClient)
    {
        _modelId = modelId ?? "gpt-4o";
        _apiKey = apiKey ?? throw new ArgumentNullException(nameof(apiKey));
        _httpClient = httpClient;

        // Configurar el header de autorización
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
            // Convertir ChatHistory al formato de OpenAI
            var messages = new List<object>();

            foreach (var message in history)
            {
                var role = message.Role.Label switch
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

            var response = await _httpClient.PostAsync(
                "https://api.openai.com/v1/chat/completions",
                content,
                cancellationToken
            );

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync(cancellationToken);

                var errorMessage = response.StatusCode switch
                {
                    System.Net.HttpStatusCode.TooManyRequests => "Límite de solicitudes excedido. Espera un minuto e intenta de nuevo.",
                    System.Net.HttpStatusCode.Unauthorized => "API Key de OpenAI inválida o sin permisos.",
                    System.Net.HttpStatusCode.NotFound => $"Modelo '{_modelId}' no encontrado en OpenAI.",
                    _ => $"Error de OpenAI API: {response.StatusCode} - {error}"
                };

                Console.WriteLine($"[ERROR] OpenAI: {response.StatusCode} - {error}");
                throw new InvalidOperationException(errorMessage);
            }

            var jsonResponse = await response.Content.ReadAsStringAsync(cancellationToken);

            using var doc = JsonDocument.Parse(jsonResponse);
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
            Console.WriteLine($"[EXCEPTION] SimpleOpenAIChatService: {ex.Message}");
            throw new InvalidOperationException($"Error conectando con OpenAI: {ex.Message}");
        }
    }

    public IAsyncEnumerable<StreamingChatMessageContent> GetStreamingChatMessageContentsAsync(
        ChatHistory history,
        PromptExecutionSettings? executionSettings = null,
        Kernel? kernel = null,
        CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException("Streaming no implementado para OpenAI.");
    }
}
