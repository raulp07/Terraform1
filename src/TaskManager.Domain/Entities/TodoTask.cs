using TaskManager.Domain.Enums;

namespace TaskManager.Domain.Entities;

/// <summary>
/// Representa la entidad principal de una Tarea en el sistema.
/// Esta clase contiene los datos puros y la lógica de negocio básica.
/// </summary>
public class TodoTask
{
    /// <summary>
    /// Identificador único de la tarea (Primary Key).
    /// Se genera automáticamente al crear la tarea en la base de datos.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// El título o nombre corto de la tarea.
    /// Ejemplo: "Comprar leche" o "Configurar Terraform".
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Descripción detallada de lo que se debe hacer.
    /// Puede ser nulo si la tarea es muy simple.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Fecha y hora en la que se creó el registro.
    /// Se inicializa por defecto con la hora actual.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Fecha límite opcional para completar la tarea.
    /// </summary>
    public DateTime? DueDate { get; set; }

    /// <summary>
    /// El estado actual de la tarea (Pendiente, En Progreso, Completada, etc).
    /// Por defecto toda tarea nueva comienza en estado 'Pending'.
    /// </summary>
    public TaskManager.Domain.Enums.TaskStatus Status { get; set; } = TaskManager.Domain.Enums.TaskStatus.Pending;

    /// <summary>
    /// Indica si la tarea es de alta prioridad.
    /// </summary>
    public bool IsHighPriority { get; set; }
}
