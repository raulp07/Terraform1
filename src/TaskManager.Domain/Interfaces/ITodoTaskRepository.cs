using TaskManager.Domain.Entities;

namespace TaskManager.Domain.Interfaces;

/// <summary>
/// Interfaz del repositorio para acceso a datos (Patrón Repository).
/// Define cómo el sistema se comunica con la base de datos de tareas.
/// </summary>
public interface ITodoTaskRepository
{
    /// <summary>
    /// Consulta todas las tareas en el almacenamiento persistente.
    /// </summary>
    Task<IEnumerable<TodoTask>> GetAllAsync();

    /// <summary>
    /// Busca una entidad de tarea por su clave primaria.
    /// </summary>
    Task<TodoTask?> GetByIdAsync(int id);

    /// <summary>
    /// Guarda una nueva tarea en la base de datos.
    /// </summary>
    Task<TodoTask> AddAsync(TodoTask entity);

    /// <summary>
    /// Elimina una tarea del almacenamiento.
    /// </summary>
    Task<bool> DeleteAsync(int id);
}
