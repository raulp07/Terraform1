# 🚀 Propuesta: API Inteligente con Redis, RAG, STT y TTS

## 📋 Descripción General

Proyecto de **API REST Inteligente** desarrollada en **C# (.NET 10)** que combina tecnologías de:
- **Redis**: Cache distribuido y gestión de sesiones
- **RAG** (Retrieval-Augmented Generation): Búsqueda semántica + IA generativa
- **STT** (Speech-to-Text): Transcripción de audio a texto
- **TTS** (Text-to-Speech): Conversión de texto a audio

---

## 📚 Glosario para Principiantes

Antes de empezar, es importante entender algunos conceptos clave:

### ¿Qué es un Framework?
> Un **framework** es como un "esqueleto" o "estructura base" que te ayuda a construir aplicaciones más rápido. En lugar de escribir todo desde cero, el framework te da herramientas y reglas predefinidas.
>
> **Ejemplo**: .NET es un framework. Es como tener una cocina equipada con todos los utensilios en lugar de fabricar cada cuchara tú mismo.

### ¿Qué es una Librería (Library)?
> Una **librería** es un conjunto de código ya escrito que puedes "importar" y usar en tu proyecto. A diferencia del framework, tú controlas cuándo y cómo usarla.
>
> **Ejemplo**: `Newtonsoft.Json` es una librería para convertir objetos a JSON. La llamas cuando la necesitas.

### ¿Qué es una API?
> **API** (Application Programming Interface) es un conjunto de reglas que permite que diferentes programas se comuniquen entre sí.
>
> **Ejemplo**: Cuando tu app del clima obtiene datos de temperatura, está llamando a una API del servicio meteorológico.

### ¿Qué es REST?
> **REST** es un estilo de diseño para APIs web. Define cómo estructurar las URLs y qué métodos HTTP usar:
> - `GET` → Obtener datos (leer)
> - `POST` → Crear datos nuevos
> - `PUT` → Actualizar datos existentes
> - `DELETE` → Eliminar datos

### ¿Qué es Docker?
> **Docker** es una herramienta que permite "empaquetar" tu aplicación con todo lo que necesita (librerías, configuración) en un "contenedor" que funciona igual en cualquier computadora.
>
> **Analogía**: Es como una caja de mudanza que contiene todo para que tu app funcione, sin importar si la abres en Windows, Mac o Linux.

### ¿Qué es Redis?
> **Redis** es una base de datos súper rápida que guarda datos en memoria RAM (no en disco). Se usa principalmente como "cache" para almacenar respuestas frecuentes y evitar procesarlas de nuevo.
>
> **Ejemplo**: Si 100 usuarios preguntan "¿Qué hora es?", Redis guarda la respuesta la primera vez y las siguientes 99 veces responde instantáneamente sin calcular de nuevo.

### ¿Qué es RAG?
> **RAG** (Retrieval-Augmented Generation) es una técnica de IA que combina:
> 1. **Retrieval** (Búsqueda): Encontrar documentos relevantes a tu pregunta
> 2. **Augmented** (Aumentado): Usar esos documentos como contexto
> 3. **Generation** (Generación): La IA genera una respuesta basada en ese contexto
>
> **Ejemplo**: Preguntas "¿Cuál es la política de vacaciones?" → RAG busca en el manual de empleados → La IA lee esa sección y te responde.

### ¿Qué es STT y TTS?
> - **STT** (Speech-to-Text): Convierte tu voz en texto escrito.
> - **TTS** (Text-to-Speech): Convierte texto escrito en audio hablado.
>
> **Ejemplo**: Siri y Alexa usan ambos. Escuchan tu pregunta (STT), procesan, y te responden con voz (TTS).

### ¿Qué es Swagger?
> **Swagger** es una herramienta visual que genera automáticamente documentación interactiva de tu API. Te permite:
> - Ver todos los endpoints disponibles
> - Probar cada endpoint directamente desde el navegador
> - Ver qué parámetros necesita cada endpoint
> - Ver ejemplos de respuestas
>
> **Es como un "control remoto" para tu API** donde puedes presionar botones (endpoints) y ver qué pasa.

### ¿Qué es un NuGet Package?
> **NuGet** es el "tienda de apps" para C#/.NET. Cuando necesitas una librería, la descargas desde NuGet con un comando.
>
> **Ejemplo**: `dotnet add package StackExchange.Redis` descarga la librería de Redis y la agrega a tu proyecto.

---

## 🎯 Caso de Uso: Asistente Virtual de Documentos

Un asistente que permite a los usuarios:
1. **Subir documentos** (PDF, Word, TXT) para indexación
2. **Hacer preguntas por voz** (STT procesa el audio)
3. **Recibir respuestas inteligentes** (RAG busca en documentos + genera respuesta)
4. **Escuchar la respuesta en audio** (TTS sintetiza la respuesta)
5. **Respuestas rápidas con caché** (Redis almacena respuestas frecuentes)

---

## 🏗️ Arquitectura del Sistema

```
┌─────────────────────────────────────────────────────────────────────────────┐
│                              CLIENTE (Web/Mobile)                            │
│                    🎤 Micrófono → Audio → POST /api/ask/voice               │
└─────────────────────────────────────────────────────────┬───────────────────┘
                                                          │
                                                          ▼
┌─────────────────────────────────────────────────────────────────────────────┐
│                               API .NET 10                                    │
├─────────────────────────────────────────────────────────────────────────────┤
│                                                                              │
│   ┌─────────────┐    ┌─────────────┐    ┌─────────────┐    ┌─────────────┐  │
│   │   STT       │    │   RAG       │    │   TTS       │    │   Redis     │  │
│   │  Service    │───▶│  Service    │───▶│  Service    │    │   Cache     │  │
│   │ (Whisper)   │    │ (Semantic   │    │ (Google/    │    │  Service    │  │
│   │             │    │  Kernel)    │    │  Azure)     │    │             │  │
│   └─────────────┘    └──────┬──────┘    └─────────────┘    └──────┬──────┘  │
│                             │                                      │         │
│                             ▼                                      ▼         │
│                    ┌─────────────────┐               ┌─────────────────┐    │
│                    │  Vector Store   │               │    Redis        │    │
│                    │  (SQLite/       │               │    Server       │    │
│                    │   Qdrant)       │               │    (Cache)      │    │
│                    └─────────────────┘               └─────────────────┘    │
│                                                                              │
└─────────────────────────────────────────────────────────────────────────────┘
```

---

## 🔄 Flujo de Datos Completo

```
Usuario habla: "¿Cuál es la política de vacaciones?"
                    │
                    ▼
┌──────────────────────────────────────────────────────────────────┐
│ PASO 1: STT (Speech-to-Text)                                     │
│ ────────────────────────────────────────────────────────────────│
│ • Recibe: audio.wav (grabación del usuario)                     │
│ • Proceso: OpenAI Whisper o Azure Speech Services               │
│ • Retorna: "¿Cuál es la política de vacaciones?"                │
└──────────────────────────────────────────────────────────────────┘
                    │
                    ▼
┌──────────────────────────────────────────────────────────────────┐
│ PASO 2: REDIS (Cache Lookup)                                     │
│ ────────────────────────────────────────────────────────────────│
│ • Busca: hash de la pregunta en cache                           │
│ • Si existe: retorna respuesta cacheada (← RÁPIDO!)             │
│ • Si no existe: continúa al paso 3                              │
└──────────────────────────────────────────────────────────────────┘
                    │
                    ▼
┌──────────────────────────────────────────────────────────────────┐
│ PASO 3: RAG (Retrieval-Augmented Generation)                     │
│ ────────────────────────────────────────────────────────────────│
│ 3a. RETRIEVAL:                                                   │
│     • Convierte pregunta a embedding (vector)                    │
│     • Busca documentos similares en Vector Store                 │
│     • Encuentra: "manual_rrhh.pdf, página 12-14"                 │
│                                                                  │
│ 3b. AUGMENTATION:                                                │
│     • Construye prompt con contexto encontrado                   │
│     • "Basándote en: [contenido PDF], responde: [pregunta]"     │
│                                                                  │
│ 3c. GENERATION:                                                  │
│     • Envía a LLM (Gemini/GPT)                                   │
│     • Retorna: "La política de vacaciones establece..."          │
└──────────────────────────────────────────────────────────────────┘
                    │
                    ▼
┌──────────────────────────────────────────────────────────────────┐
│ PASO 4: REDIS (Cache Store)                                      │
│ ────────────────────────────────────────────────────────────────│
│ • Guarda: { pregunta_hash: respuesta } con TTL de 1 hora        │
│ • Próxima vez la misma pregunta → respuesta instantánea         │
└──────────────────────────────────────────────────────────────────┘
                    │
                    ▼
┌──────────────────────────────────────────────────────────────────┐
│ PASO 5: TTS (Text-to-Speech)                                     │
│ ────────────────────────────────────────────────────────────────│
│ • Recibe: "La política de vacaciones establece..."               │
│ • Proceso: Google TTS o Azure Speech Services                    │
│ • Retorna: audio_respuesta.mp3                                   │
└──────────────────────────────────────────────────────────────────┘
                    │
                    ▼
          Usuario escucha la respuesta 🔊
```

---

## 📁 Estructura del Proyecto

```
Terraform1/
├── 📂 src/
│   ├── 📂 SmartAssistant.API/
│   │   ├── Controllers/
│   │   │   ├── DocumentsController.cs      # Subida de documentos
│   │   │   ├── QueryController.cs          # Consultas texto/voz
│   │   │   └── HealthController.cs
│   │   ├── Program.cs
│   │   └── appsettings.json
│   │
│   ├── 📂 SmartAssistant.Application/
│   │   ├── Interfaces/
│   │   │   ├── ISpeechToTextService.cs
│   │   │   ├── ITextToSpeechService.cs
│   │   │   ├── IRagService.cs
│   │   │   └── ICacheService.cs
│   │   ├── Services/
│   │   │   ├── AssistantOrchestrator.cs    # Coordina STT→RAG→TTS
│   │   │   └── DocumentIndexer.cs
│   │   └── DTOs/
│   │       ├── QueryRequest.cs
│   │       └── QueryResponse.cs
│   │
│   ├── 📂 SmartAssistant.Infrastructure/
│   │   ├── Speech/
│   │   │   ├── WhisperSttService.cs        # STT con Whisper
│   │   │   └── GoogleTtsService.cs         # TTS con Google
│   │   ├── RAG/
│   │   │   ├── SemanticKernelRagService.cs # RAG con Semantic Kernel
│   │   │   └── SqliteVectorStore.cs        # Almacén de embeddings
│   │   └── Cache/
│   │       └── RedisCacheService.cs        # Redis para cache
│   │
│   └── 📂 SmartAssistant.Domain/
│       └── Entities/
│           ├── Document.cs
│           └── QueryHistory.cs
│
├── 📂 docker/
│   ├── docker-compose.yml                   # Redis + API
│   └── redis.conf
│
└── 📂 docs/
    └── PROPUESTA_PROYECTO.md
```

---

## 🔧 Stack Tecnológico

### Backend (C# .NET 10)
| Componente | Tecnología | ¿Para qué sirve? |
|------------|------------|------------------|
| Framework | .NET 10 Web API | Base para construir la API REST |
| RAG Engine | Microsoft Semantic Kernel | Librería para conectar con IA y hacer RAG |
| LLM Provider | Google Gemini 2.0 Flash | El "cerebro" de IA que genera respuestas |
| Embeddings | Google text-embedding-004 | Convierte texto en vectores numéricos para búsqueda semántica |
| Vector Store | SQLite-vec (local) / Qdrant (prod) | Base de datos para guardar y buscar vectores |

### Speech Services
| Servicio | Tecnología | ¿Para qué sirve? |
|----------|------------|------------------|
| STT | OpenAI Whisper (local) o Azure Speech | Convierte audio en texto |
| TTS | Google Cloud TTS o Azure Speech | Convierte texto en audio hablado |

### Cache & Storage
| Componente | Tecnología | ¿Para qué sirve? |
|------------|------------|------------------|
| Cache | Redis 7.0 | Almacena respuestas frecuentes para responder más rápido |
| Documents DB | SQLite (dev) / PostgreSQL (prod) | Guarda información de los documentos subidos |

---

## 📊 Endpoints de la API (Para Probar en Swagger)

> [!TIP]
> **Swagger** estará disponible en `http://localhost:8080/swagger` una vez que la API esté corriendo. Desde ahí podrás probar todos estos endpoints visualmente.

```
📌 Documents (Gestión de Documentos)
├── POST   /api/documents/upload          # Subir PDF/Word/TXT
├── GET    /api/documents                 # Listar documentos indexados
├── DELETE /api/documents/{id}            # Eliminar documento
└── POST   /api/documents/{id}/reindex    # Re-indexar documento

📌 Query (Consultas al Asistente)
├── POST   /api/query/text                # Pregunta en texto
│          Body: { "question": "..." }
│          Response: { "answer": "...", "sources": [...] }
│
├── POST   /api/query/voice               # Pregunta en audio
│          Body: Form-data con audio file
│          Response: { "transcription": "...", "answer": "...", "audioUrl": "..." }
│
└── GET    /api/query/history             # Historial de preguntas

📌 Cache (Administración de Redis)
├── GET    /api/cache/stats               # Estadísticas de hit/miss
├── DELETE /api/cache                     # Limpiar cache completo
└── DELETE /api/cache/{key}               # Eliminar entrada específica
```

---

## 🧪 Guía de Pruebas con Swagger

### ¿Cómo Acceder a Swagger?

1. **Inicia la API** (ver sección de comandos más abajo)
2. **Abre tu navegador** y ve a: `http://localhost:8080/swagger`
3. **Verás una interfaz** con todos los endpoints organizados por categoría

### Ejemplo: Probar el Endpoint de Consulta de Texto

1. En Swagger, busca la sección **Query**
2. Haz clic en `POST /api/query/text`
3. Haz clic en **"Try it out"** (botón azul)
4. En el campo **Request body**, escribe:
   ```json
   {
     "question": "¿Cuál es la política de vacaciones?"
   }
   ```
5. Haz clic en **"Execute"**
6. Verás la respuesta abajo con:
   - **Code**: 200 si fue exitoso
   - **Response body**: La respuesta del asistente

### Ejemplo: Probar el Endpoint de Consulta por Voz

1. En Swagger, busca `POST /api/query/voice`
2. Haz clic en **"Try it out"**
3. En el campo de archivo, **selecciona un archivo .wav o .mp3** con tu pregunta grabada
4. Haz clic en **"Execute"**
5. La respuesta incluirá:
   - `transcription`: Lo que entendió de tu audio
   - `answer`: La respuesta del asistente
   - `audioBase64`: El audio de la respuesta (codificado)

---

## 💻 Ejemplos de Código con Explicaciones Detalladas

### 1. Servicio STT (Speech-to-Text) con Whisper

```csharp
// ============================================================================
// ARCHIVO: Infrastructure/Speech/WhisperSttService.cs
// PROPÓSITO: Convertir audio (voz) en texto usando OpenAI Whisper
// ============================================================================

// "using" importa librerías que necesitamos. Es como decir "voy a usar estas herramientas"
using System.Net.Http;              // Para hacer peticiones HTTP a otros servicios
using System.Net.Http.Json;         // Para convertir JSON automáticamente
using Microsoft.Extensions.Configuration; // Para leer configuración de appsettings.json

// Un "namespace" es como una carpeta que organiza nuestro código
namespace SmartAssistant.Infrastructure.Speech
{
    /// <summary>
    /// Servicio que convierte audio a texto usando la API de Whisper.
    /// Implementa la interfaz ISpeechToTextService (contrato que define qué métodos debe tener).
    /// </summary>
    public class WhisperSttService : ISpeechToTextService
    {
        // "_httpClient" es una herramienta para hacer peticiones HTTP (GET, POST, etc.)
        // El guión bajo "_" es una convención para indicar que es una variable privada de la clase
        private readonly HttpClient _httpClient;
        
        // URL donde corre el servicio de Whisper (ej: http://localhost:9000)
        private readonly string _whisperApiUrl;

        /// <summary>
        /// Constructor: se ejecuta cuando creamos una instancia de esta clase.
        /// Los parámetros son "inyectados" automáticamente por .NET (Dependency Injection).
        /// </summary>
        /// <param name="httpClient">Cliente HTTP que .NET nos proporciona automáticamente</param>
        /// <param name="config">Objeto para leer configuración de appsettings.json</param>
        public WhisperSttService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            // Lee la URL de Whisper desde la configuración, si no existe usa localhost:9000
            _whisperApiUrl = config["Whisper:ApiUrl"] ?? "http://localhost:9000";
        }

        /// <summary>
        /// Método principal que transcribe audio a texto.
        /// "async" significa que es asincrónico (no bloquea mientras espera respuesta).
        /// "Task<string>" significa que retornará un texto cuando termine.
        /// </summary>
        /// <param name="audioStream">El archivo de audio como un "stream" (flujo de bytes)</param>
        /// <param name="language">Idioma del audio (por defecto español "es")</param>
        /// <returns>El texto transcrito del audio</returns>
        public async Task<string> TranscribeAsync(Stream audioStream, string language = "es")
        {
            // "using" aquí significa: cuando termine, libera la memoria de este objeto
            // MultipartFormDataContent es para enviar archivos en peticiones HTTP
            using var content = new MultipartFormDataContent();
            
            // Agregamos el archivo de audio al formulario
            content.Add(new StreamContent(audioStream), "file", "audio.wav");
            
            // Agregamos el idioma como parámetro
            content.Add(new StringContent(language), "language");

            // Enviamos la petición POST a Whisper y esperamos la respuesta
            // "await" significa: espera aquí hasta que llegue la respuesta, pero sin bloquear
            var response = await _httpClient.PostAsync(
                $"{_whisperApiUrl}/v1/audio/transcriptions",  // URL del endpoint
                content                                        // Datos a enviar
            );
            
            // Si hubo error (código 400, 500, etc.), lanza una excepción
            response.EnsureSuccessStatusCode();

            // Convierte la respuesta JSON a un objeto WhisperResponse
            var result = await response.Content.ReadFromJsonAsync<WhisperResponse>();
            
            // Retorna el texto, o cadena vacía si no hay resultado
            // El "?." es el operador de navegación segura: si result es null, no falla
            return result?.Text ?? string.Empty;
        }
    }

    /// <summary>
    /// Clase que representa la estructura de la respuesta de Whisper.
    /// Debe coincidir con el JSON que retorna el servicio.
    /// </summary>
    public class WhisperResponse
    {
        public string Text { get; set; } = string.Empty;
    }
}
```

### 2. Servicio RAG con Semantic Kernel

```csharp
// ============================================================================
// ARCHIVO: Infrastructure/RAG/SemanticKernelRagService.cs
// PROPÓSITO: Implementar RAG (Retrieval-Augmented Generation) para responder
//            preguntas basándose en documentos indexados
// ============================================================================

using Microsoft.SemanticKernel;  // Librería de Microsoft para trabajar con IA

namespace SmartAssistant.Infrastructure.RAG
{
    /// <summary>
    /// Servicio de RAG (Retrieval-Augmented Generation).
    /// 
    /// ¿QUÉ ES RAG?
    /// Es una técnica que combina:
    /// 1. BUSCAR documentos relevantes a la pregunta
    /// 2. USAR esos documentos como contexto
    /// 3. GENERAR una respuesta con IA basada en ese contexto
    /// 
    /// Esto es mejor que solo preguntarle a la IA, porque la IA puede
    /// "inventar" información. Con RAG, la IA solo responde con lo que
    /// encuentra en tus documentos.
    /// </summary>
    public class SemanticKernelRagService : IRagService
    {
        // "Kernel" es el objeto principal de Semantic Kernel que conecta con la IA
        private readonly Kernel _kernel;
        
        // "Vector Store" es donde guardamos los documentos ya procesados
        // Los documentos se convierten en "vectores" (listas de números) para poder
        // buscar por similitud semántica (significado), no solo por palabras exactas
        private readonly IVectorStore _vectorStore;
        
        // Servicio para generar "embeddings" (convertir texto a vectores)
        private readonly ITextEmbeddingGenerationService _embeddingService;

        // Constructor con inyección de dependencias
        public SemanticKernelRagService(
            Kernel kernel,
            IVectorStore vectorStore,
            ITextEmbeddingGenerationService embeddingService)
        {
            _kernel = kernel;
            _vectorStore = vectorStore;
            _embeddingService = embeddingService;
        }

        /// <summary>
        /// Método principal que procesa una pregunta y genera una respuesta.
        /// </summary>
        /// <param name="question">La pregunta del usuario en texto</param>
        /// <returns>Objeto con la respuesta y las fuentes usadas</returns>
        public async Task<RagResponse> QueryAsync(string question)
        {
            // ══════════════════════════════════════════════════════════════
            // PASO 1: GENERAR EMBEDDING DE LA PREGUNTA
            // ══════════════════════════════════════════════════════════════
            // Convertimos la pregunta en un "vector" (lista de números).
            // Esto permite buscar documentos con significado similar,
            // no solo con las mismas palabras.
            // 
            // Ejemplo: "vacaciones" y "días libres" tendrán vectores similares
            // aunque no compartan palabras.
            var questionEmbedding = await _embeddingService.GenerateEmbeddingAsync(question);

            // ══════════════════════════════════════════════════════════════
            // PASO 2: BUSCAR DOCUMENTOS RELEVANTES (RETRIEVAL)
            // ══════════════════════════════════════════════════════════════
            // Buscamos en nuestra base de datos de vectores los documentos
            // más similares a la pregunta.
            var relevantDocs = await _vectorStore.SearchAsync(
                queryVector: questionEmbedding,  // Vector de la pregunta
                topK: 5,                         // Queremos los 5 más relevantes
                minScore: 0.7f                   // Solo los que tengan 70%+ de similitud
            );

            // ══════════════════════════════════════════════════════════════
            // PASO 3: CONSTRUIR EL CONTEXTO (AUGMENTATION)
            // ══════════════════════════════════════════════════════════════
            // Juntamos el contenido de todos los documentos encontrados
            // para dárselo a la IA como "contexto".
            var context = string.Join("\n\n", relevantDocs.Select(d => d.Content));

            // ══════════════════════════════════════════════════════════════
            // PASO 4: GENERAR RESPUESTA CON IA (GENERATION)
            // ══════════════════════════════════════════════════════════════
            // Creamos un "prompt" (instrucciones para la IA) que incluye:
            // - Instrucciones de cómo comportarse
            // - El contexto de los documentos encontrados
            // - La pregunta original
            //
            // Las triples comillas """ permiten escribir texto en varias líneas
            var prompt = $"""
                Eres un asistente experto. Responde la pregunta basándote ÚNICAMENTE 
                en el siguiente contexto. Si no encuentras la información, di que no la tienes.

                CONTEXTO:
                {context}

                PREGUNTA: {question}

                RESPUESTA:
                """;

            // Enviamos el prompt a la IA y esperamos la respuesta
            var response = await _kernel.InvokePromptAsync(prompt);

            // ══════════════════════════════════════════════════════════════
            // PASO 5: RETORNAR RESULTADO
            // ══════════════════════════════════════════════════════════════
            return new RagResponse
            {
                Answer = response.ToString(),
                Sources = relevantDocs.Select(d => d.SourceDocument).ToList()
            };
        }
    }

    /// <summary>
    /// Clase que representa la respuesta del servicio RAG.
    /// </summary>
    public class RagResponse
    {
        /// <summary>La respuesta generada por la IA</summary>
        public string Answer { get; set; } = string.Empty;
        
        /// <summary>Lista de documentos que se usaron como fuente</summary>
        public List<string> Sources { get; set; } = new();
    }
}
```

### 3. Servicio de Cache con Redis

```csharp
// ============================================================================
// ARCHIVO: Infrastructure/Cache/RedisCacheService.cs
// PROPÓSITO: Almacenar y recuperar respuestas frecuentes para mejorar velocidad
// ============================================================================

using StackExchange.Redis;        // Librería oficial de Redis para .NET
using System.Text.Json;           // Para convertir objetos a JSON y viceversa
using System.Security.Cryptography; // Para generar hashes

namespace SmartAssistant.Infrastructure.Cache
{
    /// <summary>
    /// Servicio de cache usando Redis.
    /// 
    /// ¿QUÉ ES CACHE?
    /// Es como una "memoria de corto plazo" para tu aplicación.
    /// Guarda resultados de operaciones costosas para no repetirlas.
    /// 
    /// EJEMPLO:
    /// - Primera vez que preguntan "¿Política de vacaciones?": 2 segundos (RAG completo)
    /// - Segunda vez la misma pregunta: 5 milisegundos (viene del cache)
    /// 
    /// ¿POR QUÉ REDIS?
    /// Redis guarda todo en memoria RAM, que es MUCHO más rápida que un disco.
    /// También puede compartirse entre múltiples servidores.
    /// </summary>
    public class RedisCacheService : ICacheService
    {
        // Conexión al servidor Redis
        private readonly IConnectionMultiplexer _redis;
        
        // "Database" es el objeto que usamos para leer/escribir en Redis
        private readonly IDatabase _db;
        
        // Tiempo predeterminado que una respuesta permanece en cache (1 hora)
        // Después de 1 hora, Redis la elimina automáticamente
        private readonly TimeSpan _defaultExpiry = TimeSpan.FromHours(1);

        public RedisCacheService(IConnectionMultiplexer redis)
        {
            _redis = redis;
            _db = redis.GetDatabase();
        }

        /// <summary>
        /// Obtiene un valor del cache.
        /// </summary>
        /// <typeparam name="T">El tipo de objeto que esperamos (ej: RagResponse)</typeparam>
        /// <param name="key">La llave única para buscar (ej: "query:abc123")</param>
        /// <returns>El objeto si existe, o null si no está en cache</returns>
        public async Task<T?> GetAsync<T>(string key)
        {
            // Buscamos el valor en Redis usando la llave
            var value = await _db.StringGetAsync(key);
            
            // Si no existe o está vacío, retornamos el valor por defecto (null)
            if (value.IsNullOrEmpty) return default;

            // Convertimos el JSON guardado de vuelta al objeto original
            return JsonSerializer.Deserialize<T>(value!);
        }

        /// <summary>
        /// Guarda un valor en el cache.
        /// </summary>
        /// <typeparam name="T">El tipo de objeto a guardar</typeparam>
        /// <param name="key">Llave única para identificar este valor</param>
        /// <param name="value">El objeto a guardar</param>
        /// <param name="expiry">Tiempo opcional antes de que expire (se borre)</param>
        public async Task SetAsync<T>(string key, T value, TimeSpan? expiry = null)
        {
            // Convertimos el objeto a JSON (texto) para guardarlo
            var json = JsonSerializer.Serialize(value);
            
            // Guardamos en Redis con la llave y el tiempo de expiración
            await _db.StringSetAsync(key, json, expiry ?? _defaultExpiry);
        }

        /// <summary>
        /// Verifica si una llave existe en el cache.
        /// Útil para saber si necesitamos procesar o ya tenemos la respuesta.
        /// </summary>
        public async Task<bool> ExistsAsync(string key)
        {
            return await _db.KeyExistsAsync(key);
        }

        /// <summary>
        /// Genera una llave única para una pregunta.
        /// 
        /// ¿POR QUÉ NECESITAMOS ESTO?
        /// Las preguntas pueden ser muy largas o tener caracteres especiales.
        /// Creamos un "hash" (resumen) corto y consistente.
        /// 
        /// IMPORTANTE: La misma pregunta siempre genera la misma llave,
        /// así que "¿Qué hora es?" y "¿QUÉ HORA ES?" generan la misma llave
        /// (después de normalizar a minúsculas).
        /// </summary>
        public string GenerateKey(string question)
        {
            // Normalizamos: minúsculas y sin espacios al inicio/final
            var normalized = question.ToLowerInvariant().Trim();
            
            // Generamos un hash SHA256 (resumen criptográfico de 256 bits)
            var hash = SHA256.HashData(Encoding.UTF8.GetBytes(normalized));
            
            // Convertimos a Base64 y tomamos los primeros 16 caracteres
            // El prefijo "query:" ayuda a identificar qué tipo de dato es
            return $"query:{Convert.ToBase64String(hash)[..16]}";
        }
    }
}
```

### 4. El Orquestador (Coordina Todo)

```csharp
// ============================================================================
// ARCHIVO: Application/Services/AssistantOrchestrator.cs
// PROPÓSITO: Coordinar el flujo completo: STT → Cache → RAG → Cache → TTS
// ============================================================================

using Microsoft.Extensions.Logging;  // Para escribir logs (mensajes de debugging)

namespace SmartAssistant.Application.Services
{
    /// <summary>
    /// El "Orquestador" es como un director de orquesta.
    /// Coordina todos los servicios en el orden correcto.
    /// 
    /// FLUJO:
    /// 1. Usuario envía audio
    /// 2. STT convierte a texto
    /// 3. Verificamos si tenemos la respuesta en cache
    /// 4. Si no, ejecutamos RAG
    /// 5. Guardamos en cache para próximas veces
    /// 6. TTS convierte respuesta a audio
    /// 7. Retornamos todo al usuario
    /// </summary>
    public class AssistantOrchestrator
    {
        // Inyectamos todos los servicios que necesitamos
        private readonly ISpeechToTextService _sttService;
        private readonly IRagService _ragService;
        private readonly ITextToSpeechService _ttsService;
        private readonly ICacheService _cacheService;
        private readonly ILogger<AssistantOrchestrator> _logger;

        public AssistantOrchestrator(
            ISpeechToTextService sttService,
            IRagService ragService,
            ITextToSpeechService ttsService,
            ICacheService cacheService,
            ILogger<AssistantOrchestrator> logger)
        {
            _sttService = sttService;
            _ragService = ragService;
            _ttsService = ttsService;
            _cacheService = cacheService;
            _logger = logger;
        }

        /// <summary>
        /// Procesa una consulta de voz completa.
        /// </summary>
        /// <param name="audioStream">El archivo de audio con la pregunta</param>
        /// <returns>Respuesta con texto, audio y metadata</returns>
        public async Task<VoiceQueryResponse> ProcessVoiceQueryAsync(Stream audioStream)
        {
            // ══════════════════════════════════════════════════════════════
            // PASO 1: SPEECH-TO-TEXT
            // ══════════════════════════════════════════════════════════════
            // Convertimos el audio del usuario en texto
            _logger.LogInformation("🎤 Iniciando transcripción de audio...");
            var transcription = await _sttService.TranscribeAsync(audioStream);
            _logger.LogInformation("📝 Transcripción: {Text}", transcription);

            // ══════════════════════════════════════════════════════════════
            // PASO 2: VERIFICAR CACHE
            // ══════════════════════════════════════════════════════════════
            // Generamos una llave única para esta pregunta
            var cacheKey = _cacheService.GenerateKey(transcription);
            
            // Buscamos si ya tenemos esta respuesta guardada
            var cachedResponse = await _cacheService.GetAsync<RagResponse>(cacheKey);

            RagResponse ragResponse;
            
            // Si encontramos la respuesta en cache, la usamos directamente
            // Esto ahorra tiempo y recursos (no llamamos a la IA)
            if (cachedResponse != null)
            {
                _logger.LogInformation("⚡ Respuesta encontrada en cache - ¡Súper rápido!");
                ragResponse = cachedResponse;
            }
            else
            {
                // ══════════════════════════════════════════════════════════════
                // PASO 3: RAG (Solo si no está en cache)
                // ══════════════════════════════════════════════════════════════
                _logger.LogInformation("🔍 No está en cache, ejecutando RAG...");
                ragResponse = await _ragService.QueryAsync(transcription);

                // ══════════════════════════════════════════════════════════════
                // PASO 4: GUARDAR EN CACHE
                // ══════════════════════════════════════════════════════════════
                // Guardamos la respuesta para que la próxima vez sea instantánea
                await _cacheService.SetAsync(cacheKey, ragResponse);
                _logger.LogInformation("💾 Respuesta guardada en cache para próximas consultas");
            }

            // ══════════════════════════════════════════════════════════════
            // PASO 5: TEXT-TO-SPEECH
            // ══════════════════════════════════════════════════════════════
            // Convertimos la respuesta de texto a audio
            _logger.LogInformation("🔊 Generando audio de respuesta...");
            var audioBytes = await _ttsService.SynthesizeAsync(ragResponse.Answer);

            // ══════════════════════════════════════════════════════════════
            // PASO 6: RETORNAR RESULTADO COMPLETO
            // ══════════════════════════════════════════════════════════════
            return new VoiceQueryResponse
            {
                Transcription = transcription,           // Lo que entendimos del audio
                Answer = ragResponse.Answer,             // La respuesta en texto
                Sources = ragResponse.Sources,           // Documentos usados como fuente
                AudioBase64 = Convert.ToBase64String(audioBytes), // Audio de respuesta
                WasCached = cachedResponse != null       // true si vino del cache
            };
        }
    }

    /// <summary>
    /// Objeto de respuesta para consultas de voz.
    /// </summary>
    public class VoiceQueryResponse
    {
        /// <summary>El texto que entendimos del audio del usuario</summary>
        public string Transcription { get; set; } = string.Empty;
        
        /// <summary>La respuesta generada por el asistente</summary>
        public string Answer { get; set; } = string.Empty;
        
        /// <summary>Lista de documentos que se usaron como referencia</summary>
        public List<string> Sources { get; set; } = new();
        
        /// <summary>El audio de la respuesta en formato Base64</summary>
        public string AudioBase64 { get; set; } = string.Empty;
        
        /// <summary>Indica si la respuesta vino del cache (más rápido)</summary>
        public bool WasCached { get; set; }
    }
}
```

---

## 🐳 Docker Compose con Explicaciones

```yaml
# ============================================================================
# ARCHIVO: docker/docker-compose.yml
# PROPÓSITO: Definir todos los servicios que necesitamos y cómo se conectan
# ============================================================================
# 
# ¿QUÉ ES DOCKER COMPOSE?
# Es una herramienta que te permite definir y ejecutar múltiples contenedores
# Docker con un solo comando. En lugar de iniciar cada servicio manualmente,
# defines todo en este archivo y ejecutas "docker compose up".

version: '3.8'  # Versión del formato de Docker Compose

services:       # Aquí definimos cada "servicio" (contenedor) que necesitamos

  # ══════════════════════════════════════════════════════════════════════════
  # REDIS - Base de datos en memoria para cache
  # ══════════════════════════════════════════════════════════════════════════
  redis:
    # La "imagen" es como un template prefabricado. Usamos la versión 7.0 de Redis
    # "alpine" es una versión muy pequeña de Linux (5MB vs 100MB+)
    image: redis:7.0-alpine
    
    # Nombre que tendrá el contenedor cuando lo ejecutemos
    container_name: smart-assistant-redis
    
    # Puertos: "host:contenedor"
    # Esto significa: el puerto 6379 de tu PC apunta al 6379 del contenedor
    ports:
      - "6379:6379"
    
    # Volúmenes: guardar datos fuera del contenedor
    # Si el contenedor se borra, los datos en "redis_data" se mantienen
    volumes:
      - redis_data:/data
    
    # Comando a ejecutar cuando inicia el contenedor
    # "--appendonly yes" significa: guardar datos en disco además de RAM
    command: redis-server --appendonly yes
    
    # Healthcheck: Docker verifica periódicamente si el servicio está bien
    # "redis-cli ping" debería responder "PONG" si Redis funciona
    healthcheck:
      test: ["CMD", "redis-cli", "ping"]
      interval: 10s     # Verificar cada 10 segundos
      timeout: 5s       # Si tarda más de 5 segundos, es fallo
      retries: 3        # 3 fallos seguidos = servicio no saludable

  # ══════════════════════════════════════════════════════════════════════════
  # WHISPER - Servicio de Speech-to-Text (convertir audio a texto)
  # ══════════════════════════════════════════════════════════════════════════
  whisper:
    # Imagen comunitaria que expone Whisper como una API web
    image: onerahmet/openai-whisper-asr-webservice:latest
    container_name: smart-assistant-whisper
    ports:
      - "9000:9000"     # Puerto donde escucha Whisper
    environment:
      # Variables de entorno = configuración del contenedor
      - ASR_MODEL=base  # Modelo "base" es un balance entre velocidad y precisión
                        # Opciones: tiny (más rápido), small, medium, large (más preciso)
      - ASR_ENGINE=openai_whisper

  # ══════════════════════════════════════════════════════════════════════════
  # API - Nuestra aplicación principal en .NET
  # ══════════════════════════════════════════════════════════════════════════
  api:
    # "build" significa: construir la imagen desde nuestro código
    build:
      context: ../              # Directorio raíz del proyecto
      dockerfile: src/SmartAssistant.API/Dockerfile  # Archivo con instrucciones de build
    container_name: smart-assistant-api
    ports:
      - "8080:8080"             # Swagger y API disponibles en puerto 8080
    environment:
      - ASPNETCORE_ENVIRONMENT=Development   # Modo desarrollo (más logs, Swagger activo)
      - Redis__ConnectionString=redis:6379   # "redis" es el nombre del servicio de arriba
      - Whisper__ApiUrl=http://whisper:9000  # Docker resuelve "whisper" al IP del contenedor
      - Gemini__ApiKey=${GEMINI_API_KEY}     # Lee la API key de tu entorno
    
    # "depends_on" define el orden de inicio
    # La API espera a que Redis esté saludable antes de iniciar
    depends_on:
      redis:
        condition: service_healthy
      whisper:
        condition: service_started

# Definición de volúmenes persistentes
# Los datos aquí sobreviven cuando eliminas contenedores
volumes:
  redis_data:
```

---

## 📅 Plan de Implementación

### Fase 1: Core Setup (2-3 días)
- [ ] Crear estructura del proyecto .NET 10
- [ ] Configurar Docker con Redis
- [ ] Implementar `ICacheService` con Redis
- [ ] Pruebas de conexión

### Fase 2: RAG Engine (3-4 días)
- [ ] Integrar Semantic Kernel
- [ ] Configurar Gemini como LLM
- [ ] Implementar Vector Store con SQLite-vec
- [ ] Endpoint `/api/query/text`
- [ ] **Pruebas en Swagger**

### Fase 3: Speech Services (3-4 días)
- [ ] Integrar Whisper para STT
- [ ] Integrar Google TTS o Azure TTS
- [ ] Endpoint `/api/query/voice`
- [ ] Orquestador completo
- [ ] **Pruebas en Swagger**

### Fase 4: Polish & Deploy (2-3 días)
- [ ] Optimizar cache hits
- [ ] Logging y métricas
- [ ] Documentación Swagger
- [ ] Deploy a Azure/AWS

---

## 🚀 Comandos para Iniciar (con explicaciones)

```powershell
# ═══════════════════════════════════════════════════════════════════════════
# PASO 1: Ir al directorio del proyecto
# ═══════════════════════════════════════════════════════════════════════════
# "cd" significa "change directory" (cambiar directorio)
cd c:\Users\raulp\OneDrive\Documents\Proyectos\Terraform1

# ═══════════════════════════════════════════════════════════════════════════
# PASO 2: Levantar Redis y Whisper con Docker
# ═══════════════════════════════════════════════════════════════════════════
# "docker compose up" lee el archivo docker-compose.yml y ejecuta los servicios
# "-f" especifica qué archivo usar
# "-d" significa "detached" (en segundo plano, no bloquea la terminal)
docker compose -f docker/docker-compose.yml up redis whisper -d

# ═══════════════════════════════════════════════════════════════════════════
# PASO 3: Verificar que Redis está corriendo
# ═══════════════════════════════════════════════════════════════════════════
# "docker exec" ejecuta un comando dentro de un contenedor
# "-it" significa interactivo con terminal
# "redis-cli ping" le pregunta a Redis si está vivo
# Respuesta esperada: PONG
docker exec -it smart-assistant-redis redis-cli ping

# ═══════════════════════════════════════════════════════════════════════════
# PASO 4: Ejecutar la API en modo desarrollo
# ═══════════════════════════════════════════════════════════════════════════
cd src/SmartAssistant.API

# "dotnet run" compila y ejecuta el proyecto
# La API quedará corriendo en http://localhost:8080
dotnet run

# ═══════════════════════════════════════════════════════════════════════════
# PASO 5: Abrir Swagger en el navegador
# ═══════════════════════════════════════════════════════════════════════════
# Abre tu navegador y ve a:
# http://localhost:8080/swagger
# 
# Ahí verás todos los endpoints y podrás probarlos

# ═══════════════════════════════════════════════════════════════════════════
# PASO 6 (OPCIONAL): Probar desde la terminal con curl
# ═══════════════════════════════════════════════════════════════════════════
# "curl" es una herramienta para hacer peticiones HTTP desde la terminal
# "-X POST" indica que es una petición POST (crear/enviar datos)
# "-H" agrega un header (encabezado)
# "-d" es el cuerpo de la petición (los datos)
curl -X POST http://localhost:8080/api/query/text `
  -H "Content-Type: application/json" `
  -d '{"question": "¿Cuál es la política de vacaciones?"}'
```

---

## 💰 Costos Estimados (Desarrollo)

| Servicio | Tier | Costo Mensual |
|----------|------|---------------|
| Redis (local Docker) | Free | $0 |
| Google Gemini API | Free tier (60 req/min) | $0 |
| Whisper (local Docker) | Free | $0 |
| Google TTS | Free tier (4M chars/mes) | $0 |
| **Total Desarrollo** | | **$0** |

### Producción (estimado)
| Servicio | Tier | Costo Mensual |
|----------|------|---------------|
| Azure Redis Cache | Basic | ~$16 |
| Google Gemini API | Pay-as-go | ~$5-20 |
| Azure Speech Services | S0 | ~$10 |
| Azure App Service | B1 | ~$13 |
| **Total Producción** | | **~$45-60 USD** |

---

> [!TIP]
> Para desarrollo local, todo corre en Docker y es **100% gratuito**. Solo necesitas una API key de Gemini (gratis en [aistudio.google.com](https://aistudio.google.com)).

---

**¿Deseas que proceda con la implementación de este proyecto?** 🚀
