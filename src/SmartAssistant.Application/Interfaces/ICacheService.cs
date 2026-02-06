// ============================================================================
// ARCHIVO: src/SmartAssistant.Application/Interfaces/ICacheService.cs
// ============================================================================

// "using" importa librerías básicas de C# para trabajar con tareas (Tasks) y tipos genéricos
using System.Threading.Tasks;
using System;

// El "namespace" organiza nuestro código. Esta interfaz vive en la capa de "Application".
namespace SmartAssistant.Application.Interfaces
{
    /// <summary>
    /// INTERFAZ: ICacheService
    /// 
    /// ¿QUÉ ES UNA INTERFAZ?
    /// Imagina que es un "contrato" o un "menú" que dice QUÉ puede hacer un servicio,
    /// pero no CÓMO lo hace.
    /// 
    /// Por ejemplo, este contrato dice: "Debes tener un método para guardar datos y otro para leerlos".
    /// No importa si los guardas en Redis, en un archivo o en memoria, solo importa que cumplas el contrato.
    /// 
    /// ¿PARA QUÉ SIRVE?
    /// Permite que el resto de la aplicación (el Director/Orquestador) use el cache
    /// sin saber los detalles técnicos complicados de Redis.
    /// </summary>
    public interface ICacheService
    {
        // --------------------------------------------------------------------------------
        // MÉTODO: GetAsync (Obtener Asincrónico)
        // --------------------------------------------------------------------------------
        // <T>: Esto es un "Genérico". Significa que este método puede devolver CUALQUIER tipo de dato.
        //      Puede ser un String, un Usuario, una RespuestaRAG, lo que sea.
        // Task<T?>: "Task" significa que es una operación asincrónica (no bloquea).
        //           "?" significa que puede devolver null (vacío) si no encuentra nada.
        // key: La clave única para buscar (ej: "usuario:123").
        Task<T?> GetAsync<T>(string key);

        // --------------------------------------------------------------------------------
        // MÉTODO: SetAsync (Guardar Asincrónico)
        // --------------------------------------------------------------------------------
        // value: El dato que queremos guardar (de tipo T).
        // expiry: (Opcional) Cuánto tiempo debe durar guardado. Si no se pone, usa el default.
        Task SetAsync<T>(string key, T value, TimeSpan? expiry = null);

        // --------------------------------------------------------------------------------
        // MÉTODO: ExistsAsync (¿Existe?)
        // --------------------------------------------------------------------------------
        // Devuelve 'true' si la clave existe en el cache, o 'false' si no.
        Task<bool> ExistsAsync(string key);

        // --------------------------------------------------------------------------------
        // MÉTODO: GenerateKey (Generar Clave)
        // --------------------------------------------------------------------------------
        // Toma una pregunta larga (ej: "¿Cuál es la política...?") y crea una clave corta y única.
        string GenerateKey(string text);
    }
}
