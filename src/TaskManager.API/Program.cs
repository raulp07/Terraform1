using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TaskManager.Application.Interfaces;
using TaskManager.Application.Services;
using TaskManager.Domain.Interfaces;
using TaskManager.Infrastructure.Repositories;

// 1. Inicia el constructor del WebApplication (Inyección de dependencias y servicios).
var builder = WebApplication.CreateBuilder(args);

// --- SECCIÓN DE SERVICIOS (Dependency Injection Container) ---
builder.WebHost.UseUrls("http://0.0.0.0:8080");
// Agrega el soporte para controladores de API.
builder.Services.AddControllers();

// Configura Swagger/OpenAPI para documentar la API visualmente.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// REGISTRO DE CAPAS (Dependency Injection)
// AddSingleton: Mantiene la misma instancia durante toda la vida de la app (ideal para nuestra lista en memoria).
builder.Services.AddSingleton<ITodoTaskRepository, InMemoryTodoTaskRepository>();

// AddScoped: Crea una nueva instancia por cada petición HTTP.
builder.Services.AddScoped<ITodoTaskService, TodoTaskService>();

// --- CONFIGURACIÓN DEL PIPELINE DE LA APP ---
var app = builder.Build();

// Si estamos en desarrollo, activamos la interfaz de Swagger UI.
// if (app.Environment.IsDevelopment())
// {
//     app.UseSwagger();
//     app.UseSwaggerUI();
// }


// Esto hará que el Swagger se vea incluso en AWS
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "TaskManager API V1");
    c.RoutePrefix = string.Empty; // Esto hace que Swagger salga NADA MÁS entrar al link
});

// Redirecciona peticiones HTTP a HTTPS.
app.UseHttpsRedirection();

// Habilita el mapeo de los controladores registrados en los servicios.
app.MapControllers();

// Inicia la ejecución de la aplicación API.
app.Run();
