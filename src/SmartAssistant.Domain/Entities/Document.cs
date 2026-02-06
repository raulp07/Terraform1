// ============================================================================
// ARCHIVO: src/SmartAssistant.Domain/Entities/Document.cs
// ============================================================================

using System; // Importamos tipos básicos como DateTime y Guid

// Namespace de Dominio: Aquí viven las "reglas del juego" y las entidades principales.
namespace SmartAssistant.Domain.Entities
{
    /// <summary>
    /// ENTIDAD: Document
    /// 
    /// Representa un documento (PDF, Word, TXT) que hemos subido al sistema.
    /// </summary>
    public class Document
    {
        // --------------------------------------------------------------------------------
        // PROPIEDADES (Datos que tiene el documento)
        // --------------------------------------------------------------------------------

        /// <summary>
        /// ID único del documento.
        /// Guid (Globally Unique Identifier) es un número muy largo casi imposible de repetir.
        /// Ejemplo: "a1b2c3d4-e5f6-7890-1234-567890abcdef"
        /// </summary>
        public Guid Id { get; set; } = Guid.NewGuid(); // Se genera uno nuevo automáticamente al crear.

        /// <summary>
        /// Nombre del archivo original (ej: "manual_usuario.pdf").
        /// </summary>
        public string FileName { get; set; } = string.Empty; // Empieza vacío para evitar errores de nulos.

        /// <summary>
        /// El contenido de texto extraído del documento.
        /// Esto es lo que la IA lee para aprender.
        /// </summary>
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// Fecha y hora en que se subió el documento.
        /// "DateTime.UtcNow" usa la hora universal (sin zona horaria) para evitar confusiones.
        /// </summary>
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Estado del procesamiento del documento.
        /// Puede ser: "Pending" (Pendiente), "Processed" (Procesado), "Error".
        /// </summary>
        public string Status { get; set; } = "Pending";
    }
}
