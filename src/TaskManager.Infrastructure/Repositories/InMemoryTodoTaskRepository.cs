using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Infrastructure.Repositories;

/// <summary>
/// Implementación del repositorio de tareas usando una lista en memoria.
/// Útil para pruebas y desarrollo inicial sin configurar bases de datos.
/// </summary>
public class InMemoryTodoTaskRepository : ITodoTaskRepository
{
    // Lista privada que simula la tabla de la base de datos.
    private readonly List<TodoTask> _tasks = new();
    private int _nextId = 1;

    /// <summary>
    /// Retorna todas las tareas de la lista.
    /// </summary>
    public async Task<IEnumerable<TodoTask>> GetAllAsync()
    {
        // Task.FromResult convierte el resultado inmediato en una Tarea asíncrona.
        return await Task.FromResult(_tasks);
    }

    /// <summary>
    /// Busca una tarea por ID usando LINQ.
    /// </summary>
    public async Task<TodoTask?> GetByIdAsync(int id)
    {
        // FirstOrDefault busca el primer elemento que coincida o devuelve null.
        return await Task.FromResult(_tasks.FirstOrDefault(t => t.Id == id));
    }

    /// <summary>
    /// Agrega una tarea a la lista y le asigna un ID autoincremental.
    /// </summary>
    public async Task<TodoTask> AddAsync(TodoTask entity)
    {
        entity.Id = _nextId++;
        _tasks.Add(entity);
        return await Task.FromResult(entity);
    }

    /// <summary>
    /// Elimina la tarea si existe en la lista.
    /// </summary>
    public async Task<bool> DeleteAsync(int id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task == null) return false;
        
        _tasks.Remove(task);
        return await Task.FromResult(true);
    }
}
