// ============================================================================
// ARCHIVO: src/SmartAssistant.Infrastructure/RAG/SqliteVectorStore.cs
// ============================================================================
// ALMACENAMIENTO VECTORIAL: SQLite (PERSISTENTE)
// ============================================================================

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using SmartAssistant.Application.Interfaces;
using SmartAssistant.Domain.Entities;

namespace SmartAssistant.Infrastructure.RAG
{
    /// <summary>
    /// IMPLEMENTACIÓN: SqliteVectorStore
    /// 
    /// Almacena documentos y vectores en SQLite para persistencia.
    /// </summary>
    public class SqliteVectorStore : IVectorStore
    {
        private readonly string _connectionString;

        public SqliteVectorStore(string? dbPath = null)
        {
            // Usar ruta por defecto si no se especifica
            _connectionString = string.IsNullOrEmpty(dbPath)
                ? "Data Source=smart_assistant_rag.db"
                : $"Data Source={dbPath}";

            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            // Crear tabla de documentos
            var createTableSql = @"
                CREATE TABLE IF NOT EXISTS Documents (
                    Id TEXT PRIMARY KEY,
                    FileName TEXT NOT NULL,
                    Content TEXT NOT NULL,
                    UploadedAt TEXT NOT NULL,
                    Status TEXT NOT NULL,
                    Vector TEXT NOT NULL
                );
                
                CREATE INDEX IF NOT EXISTS idx_documents_filename ON Documents(FileName);
            ";

            using var command = connection.CreateCommand();
            command.CommandText = createTableSql;
            command.ExecuteNonQuery();
        }

        public async Task SaveAsync(Document document, float[] vector)
        {
            // Convertir vector a JSON para almacenamiento
            var vectorJson = SerializeVector(vector);

            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var sql = @"
                INSERT OR REPLACE INTO Documents (Id, FileName, Content, UploadedAt, Status, Vector)
                VALUES (@Id, @FileName, @Content, @UploadedAt, @Status, @Vector)
            ";

            using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", document.Id.ToString());
            command.Parameters.AddWithValue("@FileName", document.FileName);
            command.Parameters.AddWithValue("@Content", document.Content);
            command.Parameters.AddWithValue("@UploadedAt", document.UploadedAt.ToString("o"));
            command.Parameters.AddWithValue("@Status", document.Status);
            command.Parameters.AddWithValue("@Vector", vectorJson);

            await command.ExecuteNonQueryAsync();
        }

        public async Task<List<SearchResult>> SearchAsync(
            ReadOnlyMemory<float> queryVector, 
            int topK = 3, 
            float minScore = 0.7f)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            // Cargar todos los documentos
            var selectSql = "SELECT Id, FileName, Content, Vector FROM Documents";
            
            using var command = new SqliteCommand(selectSql, connection);
            using var reader = await command.ExecuteReaderAsync();

            var documents = new List<(string Id, string FileName, string Content, float[] Vector)>();

            while (await reader.ReadAsync())
            {
                var vector = DeserializeVector(reader.GetString(3));
                documents.Add((
                    Id: reader.GetString(0),
                    FileName: reader.GetString(1),
                    Content: reader.GetString(2),
                    Vector: vector
                ));
            }

            // Calcular similitud coseno para cada documento
            var queryArray = queryVector.ToArray();
            
            var scoredResults = documents
                .Select(doc => new
                {
                    Doc = doc,
                    Similarity = CosineSimilarity(queryArray, doc.Vector)
                })
                .Where(x => x.Similarity >= minScore)
                .OrderByDescending(x => x.Similarity)
                .Take(topK)
                .Select(x => new SearchResult
                {
                    Content = x.Doc.Content,
                    SourceDocument = x.Doc.FileName,
                    Score = x.Similarity
                })
                .ToList();

            return scoredResults;
        }

        // === MÉTODOS AUXILIARES ===

        private static string SerializeVector(float[] vector)
        {
            return "[" + string.Join(",", vector) + "]";
        }

        private static float[] DeserializeVector(string json)
        {
            var cleanJson = json.Trim('[', ']');
            var parts = cleanJson.Split(',');
            var result = new float[parts.Length];
            
            for (int i = 0; i < parts.Length; i++)
            {
                result[i] = float.Parse(parts[i].Trim());
            }
            
            return result;
        }

        private static float CosineSimilarity(float[] vectorA, float[] vectorB)
        {
            if (vectorA.Length != vectorB.Length) return 0.0f;

            float dotProduct = 0.0f;
            float magnitudeA = 0.0f;
            float magnitudeB = 0.0f;

            for (int i = 0; i < vectorA.Length; i++)
            {
                dotProduct += vectorA[i] * vectorB[i];
                magnitudeA += vectorA[i] * vectorA[i];
                magnitudeB += vectorB[i] * vectorB[i];
            }

            return dotProduct / ((float)Math.Sqrt(magnitudeA) * (float)Math.Sqrt(magnitudeB));
        }

        // === MÉTODOS PARA DEBUG ===

        public async Task<List<Document>> GetAllDocumentsAsync()
        {
            var documents = new List<Document>();

            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var sql = "SELECT Id, FileName, Content, UploadedAt, Status FROM Documents";
            
            using var command = new SqliteCommand(sql, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                documents.Add(new Document
                {
                    Id = Guid.Parse(reader.GetString(0)),
                    FileName = reader.GetString(1),
                    Content = reader.GetString(2),
                    UploadedAt = DateTime.Parse(reader.GetString(3)),
                    Status = reader.GetString(4)
                });
            }

            return documents;
        }

        public async Task ClearAsync()
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Documents";
            await command.ExecuteNonQueryAsync();
        }
    }
}
