namespace TaskManager.Application.DTOs;

/// <summary>
/// Objeto de Transferencia de Datos (DTO) para representar una tarea en la API.
/// Se usa para no exponer directamente la entidad de Dominio a la red.
/// </summary>
public class TodoTaskDto
{
    /// <summary>
    /// ID de la tarea devuelto al cliente.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Título de la tarea.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Descripción opcional.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Representación en texto del estado (ej: "Pending", "Completed").
    /// </summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// Marca de tiempo de creación.
    /// </summary>
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// DTO especializado para la creación de una nueva tarea.
/// Solo contiene los campos necesarios para dar de alta un registro.
/// </summary>
public class CreateTodoTaskRequest
{
    /// <summary>
    /// El título es obligatorio para crear la tarea.
    /// Recibe: String de hasta 100 caracteres.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Descripción opcional.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Fecha de vencimiento opcional.
    /// Recibe: Formato ISO 8601 (yyyy-MM-ddTHH:mm:ssZ).
    /// </summary>
    public DateTime? DueDate { get; set; }

    /// <summary>
    /// Define si es prioritaria desde el inicio.
    /// Recibe: true o false.
    /// </summary>
    public bool IsHighPriority { get; set; }
}
