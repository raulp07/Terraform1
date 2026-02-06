// ============================================================================
// ARCHIVO: src/SmartAssistant.Infrastructure/Cache/RedisCacheService.cs
// ============================================================================

// Importamos las herramientas (librerías) que vamos a usar:
using StackExchange.Redis;         // Librería oficial para conectarse a Redis
using System.Text.Json;            // Para convertir objetos a texto JSON
using System.Security.Cryptography; // Para encriptar/hacer hash de las claves
using System.Text;                 // Para trabajar con texto y codificaciones
using SmartAssistant.Application.Interfaces; // Para usar la interfaz ICacheService que creamos antes

namespace SmartAssistant.Infrastructure.Cache
{
    /// <summary>
    /// IMPLEMENTACIÓN: RedisCacheService
    /// 
    /// Esta clase es la que realmente hace el trabajo sucio de hablar con Redis.
    /// Cumple con el contrato (interfaz) "ICacheService".
    /// </summary>
    public class RedisCacheService : ICacheService
    {
        // _redis: Es la conexión abierta con el servidor de Redis.
        // "readonly" significa que esta variable no se puede cambiar después de crear la clase.
        private readonly IConnectionMultiplexer _redis;

        // _db: Es la base de datos específica dentro de Redis que vamos a usar.
        private readonly IDatabase _db;

        // _defaultExpiry: Tiempo por defecto que duran los datos (1 hora).
        // TimeSpan.FromHours(1) crea un objeto que representa "1 hora".
        private readonly TimeSpan _defaultExpiry = TimeSpan.FromHours(1);

        // --------------------------------------------------------------------------------
        // CONSTRUCTOR
        // --------------------------------------------------------------------------------
        // Se ejecuta una sola vez cuando el programa crea esta clase.
        // Recibe la conexión a Redis (_redis) que el sistema le entrega automáticamente (Inyección de Dependencias).
        public RedisCacheService(IConnectionMultiplexer redis)
        {
            _redis = redis;
            // Obtenemos la base de datos por defecto de Redis (generalmente la 0)
            _db = redis.GetDatabase();
        }

        // --------------------------------------------------------------------------------
        // MÉTODO: GetAsync (Implementación)
        // --------------------------------------------------------------------------------
        public async Task<T?> GetAsync<T>(string key)
        {
            // Paso 1: Pedirle a Redis el valor asociado a la clave "key".
            // "await" espera a que Redis responda sin congelar la aplicación.
            // RedisValue es un tipo especial de dato que usa la librería.
            var value = await _db.StringGetAsync(key);

            // Paso 2: Verificar si Redis nos dio algo o estaba vacío.
            // IsNullOrEmpty verifica si es null o texto vacío "".
            if (value.IsNullOrEmpty)
            {
                return default; // Devuelve null (o el valor por defecto del tipo T)
            }

            // Paso 3: Convertir el texto JSON que nos dio Redis de vuelta a un Objeto C# (Deserializar).
            // Convertimos el valor de Redis a string explícitamente para evitar ambigüedad en .NET 10
            string? json = value;
            return JsonSerializer.Deserialize<T>(json!);
        }

        // --------------------------------------------------------------------------------
        // MÉTODO: SetAsync (Implementación)
        // --------------------------------------------------------------------------------
        public async Task SetAsync<T>(string key, T value, TimeSpan? expiry = null)
        {
            // Paso 1: Convertir el objeto C# (value) a texto JSON (Serializar).
            // Redis solo entiende bytes o texto, no objetos complejos de C#.
            var json = JsonSerializer.Serialize(value);

            // Paso 2: Guardar en Redis.
            // expiry ?? _defaultExpiry significa: "si expiry tiene valor úsalo, si no, usa _defaultExpiry".
            await _db.StringSetAsync(key, json, expiry ?? _defaultExpiry);
        }

        // --------------------------------------------------------------------------------
        // MÉTODO: ExistsAsync (Implementación)
        // --------------------------------------------------------------------------------
        public async Task<bool> ExistsAsync(string key)
        {
            // Pregunta simple a Redis: ¿Tienes algo guardado con esta clave?
            return await _db.KeyExistsAsync(key);
        }

        // --------------------------------------------------------------------------------
        // MÉTODO: GenerateKey (Implementación)
        // --------------------------------------------------------------------------------
        public string GenerateKey(string question)
        {
            // Paso 1: Limpiar la pregunta.
            // "Hola MUNDO  " -> "hola mundo"
            // ToLowerInvariant(): Convierte a minúsculas respetando reglas universales.
            // Trim(): Elimina espacios al inicio y final.
            var normalized = question.ToLowerInvariant().Trim();

            // Paso 2: Crear un "Hash" (huella digital única).
            // SHA256 convierte cualquier texto en una secuencia única de bytes.
            // Si cambia una sola letra, el hash cambia totalmente.
            var hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(normalized));

            // Paso 3: Convertir los bytes a texto legible (Base64) y tomar solo los primeros 16 caracteres.
            // Esto nos da una clave corta y manejable como "query:A1B2C3D4..."
            var hashString = Convert.ToBase64String(hashBytes);

            // [..16] es un "Range Operator" de C# moderno, toma desde el inicio (0) hasta el 16.
            return $"query:{hashString[..16]}";
        }
    }
}
