using TaskManager.Application.DTOs;

namespace TaskManager.Application.Interfaces;

/// <summary>
/// Interfaz que define las operaciones de negocio para las tareas.
/// La Capa de Aplicación se encarga de orquestar la lógica.
/// </summary>
public interface ITodoTaskService
{
    /// <summary>
    /// Obtiene todas las tareas registradas en el sistema.
    /// Devuelve: Una colección de DTOs de tareas.
    /// </summary>
    Task<IEnumerable<TodoTaskDto>> GetAllAsync();

    /// <summary>
    /// Busca una tarea específica por su identificador único.
    /// Recibe: id (entero).
    /// Devuelve: DTO de la tarea o null si no se encuentra.
    /// </summary>
    Task<TodoTaskDto?> GetByIdAsync(int id);

    /// <summary>
    /// Crea una nueva tarea procesando la petición del usuario.
    /// Recibe: Objeto CreateTodoTaskRequest con los datos de entrada.
    /// Devuelve: El DTO de la tarea recién creada con su ID generado.
    /// </summary>
    Task<TodoTaskDto> CreateAsync(CreateTodoTaskRequest request);

    /// <summary>
    /// Elimina una tarea permanentemente.
    /// Recibe: id (entero).
    /// Devuelve: booleano indicando si la operación fue exitosa.
    /// </summary>
    Task<bool> DeleteAsync(int id);
}
