using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.DTOs;
using TaskManager.Application.Interfaces;

namespace TaskManager.API.Controllers;

/// <summary>
/// Controlador de la API para la gestión de tareas.
/// Define los puntos de entrada (endpoints) HTTP.
/// </summary>
[ApiController]
[Route("api/[controller]")] // Define la ruta base como: api/tasks
public class TasksController : ControllerBase
{
    private readonly ITodoTaskService _taskService;

    /// <summary>
    /// Inyecta el servicio de aplicación para manejar la lógica.
    /// </summary>
    public TasksController(ITodoTaskService taskService)
    {
        _taskService = taskService;
    }

    /// <summary>
    /// GET: api/tasks
    /// Retorna la lista completa de tareas.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TodoTaskDto>>> GetTasks()
    {
        var tasks = await _taskService.GetAllAsync();
        return Ok(tasks); // Devuelve HTTP 200 OK con la lista.
    }

    /// <summary>
    /// GET: api/tasks/{id}
    /// Busca una tarea por su identificador.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<TodoTaskDto>> GetTask(int id)
    {
        var task = await _taskService.GetByIdAsync(id);
        
        if (task == null)
        {
            // Devuelve HTTP 404 si no existe.
            return NotFound(new { message = $"No se encontró la tarea con ID {id}" });
        }

        return Ok(task);
    }

    /// <summary>
    /// POST: api/tasks
    /// Crea una nueva tarea en el sistema.
    /// Recibe: JSON con el título, descripción, etc.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<TodoTaskDto>> CreateTask([FromBody] CreateTodoTaskRequest request)
    {
        // Validamos que el título no venga vacío.
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return BadRequest("El título es obligatorio.");
        }

        var createdTask = await _taskService.CreateAsync(request);

        // Devuelve HTTP 201 Created y la cabecera 'Location' hacia el nuevo recurso.
        return CreatedAtAction(nameof(GetTask), new { id = createdTask.Id }, createdTask);
    }

    /// <summary>
    /// DELETE: api/tasks/{id}
    /// Elimina una tarea por su ID.
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTask(int id)
    {
        var deleted = await _taskService.DeleteAsync(id);
        
        if (!deleted)
        {
            return NotFound();
        }

        return NoContent(); // Devuelve HTTP 204 No Content (Éxito sin cuerpo).
    }
}
