using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Embeddings;
using SmartAssistant.Application.DTOs;
using SmartAssistant.Application.Interfaces;

namespace SmartAssistant.Infrastructure.RAG
{
    public class SemanticKernelRagService : IRagService
    {
        private readonly IChatCompletionService _chatService;
        private readonly IVectorStore _vectorStore;
        private readonly ITextEmbeddingGenerationService _embeddingService;

        public SemanticKernelRagService(
            IChatCompletionService chatService,
            IVectorStore vectorStore,
            ITextEmbeddingGenerationService embeddingService)
        {
            _chatService = chatService;
            _vectorStore = vectorStore;
            _embeddingService = embeddingService;
        }

        public async Task<RagResponse> QueryAsync(string question)
        {
            // PASO 1: Vectorizar la pregunta
            var questionEmbedding = await _embeddingService.GenerateEmbeddingAsync(question);

            // PASO 2: Buscar documentos relevantes
            var relevantDocs = await _vectorStore.SearchAsync(
                queryVector: questionEmbedding,
                topK: 3,
                minScore: 0.1f
            );

            string context = relevantDocs.Count == 0
                ? "No hay información relevante en los documentos."
                : string.Join("\n\n---\n\n", relevantDocs.Select(d => d.Content));

            // PASO 3: Crear el prompt y enviarlo al chat
            var prompt = $@"Eres un asistente útil y preciso.
Usa el siguiente CONTEXTO para responder la PREGUNTA del usuario.
Si la respuesta no está en el contexto, responde directamente.

CONTEXTO:
{context}

PREGUNTA:
{question}

RESPUESTA:";

            var chatHistory = new ChatHistory();
            chatHistory.AddUserMessage(prompt);

            var response = await _chatService.GetChatMessageContentsAsync(chatHistory);

            return new RagResponse
            {
                Answer = response.FirstOrDefault()?.Content ?? "Sin respuesta",
                Sources = relevantDocs.Select(d => d.SourceDocument).Distinct().ToList()
            };
        }
    }
}
