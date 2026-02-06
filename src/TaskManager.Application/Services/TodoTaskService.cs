using TaskManager.Application.DTOs;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Application.Services;

/// <summary>
/// Clase de servicio que implementa la lógica de negocio para tareas.
/// Aquí se realiza el mapeo entre Entidades de Dominio y DTOs.
/// </summary>
public class TodoTaskService : ITodoTaskService
{
    // Dependencia del repositorio, inyectada vía constructor.
    private readonly ITodoTaskRepository _repository;

    /// <summary>
    /// Constructor del servicio.
    /// Recibe: Una instancia de ITodoTaskRepository mediante Inyección de Dependencias.
    /// </summary>
    public TodoTaskService(ITodoTaskRepository repository)
    {
        _repository = repository;
    }

    /// <summary>
    /// Recupera todas las tareas y las convierte a DTOs.
    /// </summary>
    public async Task<IEnumerable<TodoTaskDto>> GetAllAsync()
    {
        // 1. Obtenemos las entidades desde el repositorio.
        var tasks = await _repository.GetAllAsync();

        // 2. Mapeamos cada entidad a un DTO (Projection).
        return tasks.Select(t => new TodoTaskDto
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            Status = t.Status.ToString(), // Convertimos el Enum a String para el cliente.
            CreatedAt = t.CreatedAt
        });
    }

    /// <summary>
    /// Busca una tarea y la mapea a DTO si existe.
    /// </summary>
    public async Task<TodoTaskDto?> GetByIdAsync(int id)
    {
        var task = await _repository.GetByIdAsync(id);
        
        if (task == null) return null;

        return new TodoTaskDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Status = task.Status.ToString(),
            CreatedAt = task.CreatedAt
        };
    }

    /// <summary>
    /// Crea una nueva entidad de dominio a partir de la petición y la guarda.
    /// </summary>
    public async Task<TodoTaskDto> CreateAsync(CreateTodoTaskRequest request)
    {
        // 1. Crear la instancia de la Entidad de Dominio.
        var newTask = new TodoTask
        {
            Title = request.Title,
            Description = request.Description,
            DueDate = request.DueDate,
            IsHighPriority = request.IsHighPriority,
            CreatedAt = DateTime.UtcNow,
            Status = TaskManager.Domain.Enums.TaskStatus.Pending // Por defecto pendiente.
        };

        // 2. Guardar en el repositorio.
        var savedTask = await _repository.AddAsync(newTask);

        // 3. Devolver el DTO con el ID generado.
        return new TodoTaskDto
        {
            Id = savedTask.Id,
            Title = savedTask.Title,
            Description = savedTask.Description,
            Status = savedTask.Status.ToString(),
            CreatedAt = savedTask.CreatedAt
        };
    }

    /// <summary>
    /// Orquesta la eliminación llamando al repositorio.
    /// </summary>
    public async Task<bool> DeleteAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }
}
