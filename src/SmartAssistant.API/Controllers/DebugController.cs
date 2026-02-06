using Microsoft.AspNetCore.Mvc;
using SmartAssistant.Application.Interfaces;
using SmartAssistant.Domain.Entities;

namespace SmartAssistant.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DebugController : ControllerBase
{
    private readonly IVectorStore _vectorStore;

    public DebugController(IVectorStore vectorStore)
    {
        _vectorStore = vectorStore;
    }

    /// <summary>
    /// Endpoint temporal para ver cuántos documentos están guardados
    /// </summary>
    [HttpGet("documents")]
    public async Task<IActionResult> GetDocuments()
    {
        // Soportar tanto InMemoryVectorStore como SqliteVectorStore
        if (_vectorStore is SmartAssistant.Infrastructure.RAG.InMemoryVectorStore inMemoryStore)
        {
            var documents = inMemoryStore.GetAllDocuments();
            return Ok(new 
            { 
                Count = documents.Count,
                StorageType = "InMemory",
                Documents = documents.Select(d => new 
                { 
                    d.Id,
                    d.FileName, 
                    Content = d.Content.Length > 100 ? d.Content.Substring(0, 100) + "..." : d.Content,
                    d.UploadedAt,
                    d.Status
                })
            });
        }
        
        if (_vectorStore is SmartAssistant.Infrastructure.RAG.SqliteVectorStore sqliteStore)
        {
            var documents = await sqliteStore.GetAllDocumentsAsync();
            return Ok(new 
            { 
                Count = documents.Count,
                StorageType = "SQLite",
                Documents = documents.Select(d => new 
                { 
                    d.Id,
                    d.FileName, 
                    Content = d.Content.Length > 100 ? d.Content.Substring(0, 100) + "..." : d.Content,
                    d.UploadedAt,
                    d.Status
                })
            });
        }
        
        return Ok(new { message = "VectorStore no soportado" });
    }

    /// <summary>
    /// Limpia todos los documentos guardados
    /// </summary>
    [HttpDelete("clear")]
    public async Task<IActionResult> ClearDocuments()
    {
        if (_vectorStore is SmartAssistant.Infrastructure.RAG.InMemoryVectorStore inMemoryStore)
        {
            inMemoryStore.Clear();
            return Ok(new { message = "Todos los documentos han sido eliminados (InMemory)." });
        }
        
        if (_vectorStore is SmartAssistant.Infrastructure.RAG.SqliteVectorStore sqliteStore)
        {
            await sqliteStore.ClearAsync();
            return Ok(new { message = "Todos los documentos han sido eliminados (SQLite)." });
        }
        
        return Ok(new { message = "No se puede clear - VectorStore no soportado" });
    }
}
