namespace TaskManager.Domain.Enums;

/// <summary>
/// Define los posibles estados de una tarea.
/// </summary>
public enum TaskStatus
{
    /// <summary>
    /// La tarea ha sido creada pero no se ha iniciado.
    /// </summary>
    Pending = 0,

    /// <summary>
    /// La tarea está actualmente en desarrollo.
    /// </summary>
    InProgress = 1,

    /// <summary>
    /// La tarea ha sido finalizada correctamente.
    /// </summary>
    Completed = 2,

    /// <summary>
    /// La tarea ha sido cancelada o descartada.
    /// </summary>
    Cancelled = 3
}
