using System.Collections.Concurrent;
using System.Text.Json;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Embeddings;
using Microsoft.Extensions.DependencyInjection;
using SmartAssistant.Application.Interfaces;
using SmartAssistant.Application.Services;
using SmartAssistant.Infrastructure.Cache;
using SmartAssistant.Infrastructure.RAG;
using SmartAssistant.Infrastructure.Speech;
using SmartAssistant.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. CONFIGURACIÓN BASE
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 2. CACHE EN MEMORIA
builder.Services.AddSingleton<ICacheService, InMemoryCacheService>();

// 3. WHISPER (STT)
builder.Services.AddHttpClient<ISpeechToTextService, WhisperSttService>();

// 4. CONFIGURAR IA (Groq, OpenAI o Gemini)
var aiProvider = builder.Configuration["AI:Provider"] ?? "Groq";
Console.WriteLine($"[INFO] AI Provider: {aiProvider}");

IChatCompletionService chatService;

switch (aiProvider.ToUpper())
{
    case "GROQ":
        chatService = ConfigureGroq(builder);
        break;
    case "OPENAI":
        chatService = ConfigureOpenAI(builder);
        break;
    case "GEMINI":
        chatService = ConfigureGemini(builder);
        break;
    default:
        throw new InvalidOperationException($"Proveedor no soportado: {aiProvider}. Usa 'Groq', 'OpenAI' o 'Gemini'.");
}

// 5. CONFIGURAR VECTOR STORE (SQLite o InMemory)
var vectorStoreType = builder.Configuration["VectorStore:Type"] ?? "SQLite";
Console.WriteLine($"[INFO] Vector Store: {vectorStoreType}");

ITextEmbeddingGenerationService embeddingService;

switch (vectorStoreType.ToUpper())
{
    case "SQLITE":
        embeddingService = ConfigureHuggingFaceEmbedding(builder);
        break;
    case "INMEMORY":
        embeddingService = new MockEmbeddingService();
        Console.WriteLine("[WARNING] Usando MockEmbeddingService (no hay búsqueda semántica real)");
        break;
    default:
        throw new InvalidOperationException($"Tipo de VectorStore no soportado: {vectorStoreType}");
}

var kb = Kernel.CreateBuilder();
kb.Services.AddSingleton<IChatCompletionService>(chatService);
kb.Services.AddSingleton<ITextEmbeddingGenerationService>(embeddingService);
var kernel = kb.Build();

builder.Services.AddSingleton<Kernel>(kernel);
builder.Services.AddSingleton<IChatCompletionService>(chatService);
builder.Services.AddSingleton<ITextEmbeddingGenerationService>(embeddingService);

// 6. SERVICIOS DE LA APP (usar SQLite si está configurado)
if (vectorStoreType.ToUpper() == "SQLITE")
{
    builder.Services.AddScoped<IVectorStore, SqliteVectorStore>();
}
else
{
    builder.Services.AddScoped<IVectorStore, InMemoryVectorStore>();
}

builder.Services.AddScoped<IDocumentIngestionService, DocumentIngestionService>();
builder.Services.AddScoped<IRagService, SemanticKernelRagService>();
builder.Services.AddScoped<ITextToSpeechService, MockTtsService>();
builder.Services.AddScoped<AssistantOrchestrator>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();
app.Run();

// === MÉTODOS DE CONFIGURACIÓN ===

static IChatCompletionService ConfigureGroq(WebApplicationBuilder builder)
{
    var apiKey = builder.Configuration["AI:Groq:ApiKey"] ?? "";
    var model = builder.Configuration["AI:Groq:Model"] ?? "llama-3.3-70b-versatile";

    Console.WriteLine($"[DEBUG] Groq Model: {model}");

    if (string.IsNullOrWhiteSpace(apiKey) || apiKey.StartsWith("TU_"))
    {
        throw new InvalidOperationException(
            "❌ API Key de Groq no configurada.\n" +
            "📝 Edita appsettings.json y configura:\n" +
            "   \"AI:Provider\": \"Groq\",\n" +
            "   \"AI:Groq:ApiKey\": \"gsk_...\"\n" +
            "💡 Obtén tu API key gratis en: https://console.groq.com/keys");
    }

    Console.WriteLine($"[DEBUG] Groq API Key configurada.");
    return new SimpleGroqChatService(modelId: model, apiKey: apiKey.Trim(), httpClient: new HttpClient());
}

static IChatCompletionService ConfigureOpenAI(WebApplicationBuilder builder)
{
    var apiKey = builder.Configuration["AI:OpenAI:ApiKey"] ?? "";
    var model = builder.Configuration["AI:OpenAI:Model"] ?? "gpt-4o";

    Console.WriteLine($"[DEBUG] OpenAI Model: {model}");

    if (string.IsNullOrWhiteSpace(apiKey) || apiKey.StartsWith("TU_"))
    {
        throw new InvalidOperationException(
            "❌ API Key de OpenAI no configurada.\n" +
            "📝 Edita appsettings.json y configura:\n" +
            "   \"AI:Provider\": \"OpenAI\",\n" +
            "   \"AI:OpenAI:ApiKey\": \"sk-...\"\n" +
            "💡 Obtén tu API key en: https://platform.openai.com/api-keys");
    }

    Console.WriteLine($"[DEBUG] OpenAI API Key configurada.");
    return new SimpleOpenAIChatService(modelId: model, apiKey: apiKey.Trim(), httpClient: new HttpClient());
}

static IChatCompletionService ConfigureGemini(WebApplicationBuilder builder)
{
    var apiKey = builder.Configuration["AI:Gemini:ApiKey"] ?? "";

    Console.WriteLine($"[DEBUG] Gemini API Key length: {apiKey.Length}");

    if (string.IsNullOrWhiteSpace(apiKey) || apiKey.StartsWith("TU_"))
    {
        throw new InvalidOperationException(
            "❌ API Key de Gemini no configurada.\n" +
            "📝 Edita appsettings.json y configura:\n" +
            "   \"AI:Provider\": \"Gemini\",\n" +
            "   \"AI:Gemini:ApiKey\": \"AIza...\"\n" +
            "💡 Obtén tu API key en: https://aistudio.google.com/app/apikey");
    }

    Console.WriteLine($"[DEBUG] Gemini API Key configurada.");
    return new SimpleGeminiChatService(modelId: "gemini-2.0-flash", apiKey: apiKey.Trim(), httpClient: new HttpClient());
}

static HuggingFaceEmbeddingService ConfigureHuggingFaceEmbedding(WebApplicationBuilder builder)
{
    var hfToken = builder.Configuration["AI:HuggingFace:ApiToken"];
    var modelId = builder.Configuration["AI:HuggingFace:ModelId"] ?? "sentence-transformers/all-MiniLM-L6-v2";

    if (!string.IsNullOrEmpty(hfToken))
    {
        Console.WriteLine($"[DEBUG] HuggingFace Token configurado.");
    }
    else
    {
        Console.WriteLine($"[DEBUG] HuggingFace sin token (rate limits públicos apply).");
    }

    Console.WriteLine($"[DEBUG] HuggingFace Model: {modelId}");
    
    return new HuggingFaceEmbeddingService(
        apiToken: hfToken,
        modelId: modelId,
        httpClient: new HttpClient());
}

// === CLASES AUXILIARES ===

public class MockEmbeddingService : ITextEmbeddingGenerationService
{
    public Task<IList<ReadOnlyMemory<float>>> GenerateEmbeddingsAsync(
        IList<string> data, Kernel? kernel = null, CancellationToken cancellationToken = default)
        => Task.FromResult<IList<ReadOnlyMemory<float>>>(new List<ReadOnlyMemory<float>> { new float[1536] });

    public IReadOnlyDictionary<string, object?> Attributes => new Dictionary<string, object?>();
}

public class MockTtsService : ITextToSpeechService
{
    public Task<byte[]> SynthesizeAsync(string text, string language = "es-ES")
        => Task.FromResult(Array.Empty<byte>());
}

public class InMemoryCacheService : ICacheService
{
    private readonly ConcurrentDictionary<string, string> _cache = new();

    public Task<T?> GetAsync<T>(string key)
    {
        if (_cache.TryGetValue(key, out var value))
            return Task.FromResult(JsonSerializer.Deserialize<T>(value));
        return Task.FromResult<T?>(default);
    }

    public Task SetAsync<T>(string key, T value, TimeSpan? expiry = null)
    {
        _cache[key] = JsonSerializer.Serialize(value);
        return Task.CompletedTask;
    }

    public Task<bool> ExistsAsync(string key) => Task.FromResult(_cache.ContainsKey(key));
    public string GenerateKey(string question) => $"mem:{question.GetHashCode()}";
}
