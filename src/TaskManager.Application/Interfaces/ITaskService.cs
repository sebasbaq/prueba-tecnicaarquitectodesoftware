using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;

namespace TaskManager.Application.Interfaces;

/// <summary>
/// Interfaz que define las operaciones de negocio para la gestión de tareas
/// Implementa el patrón Repository con operaciones CRUD y funcionalidades avanzadas
/// </summary>
public interface ITaskService
{
    /// <summary>
    /// Obtiene todas las tareas activas del sistema
    /// </summary>
    /// <returns>Lista de tareas activas</returns>
    Task<IEnumerable<TaskItem>> GetAllTasksAsync();

    /// <summary>
    /// Obtiene una tarea específica por su ID
    /// </summary>
    /// <param name="id">Identificador único de la tarea</param>
    /// <returns>La tarea encontrada o null si no existe</returns>
    Task<TaskItem?> GetTaskByIdAsync(int id);

    /// <summary>
    /// Obtiene tareas filtradas por estado
    /// </summary>
    /// <param name="status">Estado de las tareas a filtrar</param>
    /// <returns>Lista de tareas con el estado especificado</returns>
    Task<IEnumerable<TaskItem>> GetTasksByStatusAsync(Domain.Enums.TaskStatus status);

    /// <summary>
    /// Obtiene tareas asignadas a un usuario específico
    /// </summary>
    /// <param name="userId">ID del usuario asignado</param>
    /// <returns>Lista de tareas asignadas al usuario</returns>
    Task<IEnumerable<TaskItem>> GetTasksByUserAsync(int userId);

    /// <summary>
    /// Obtiene tareas filtradas por prioridad
    /// </summary>
    /// <param name="priority">Prioridad de las tareas a filtrar</param>
    /// <returns>Lista de tareas con la prioridad especificada</returns>
    Task<IEnumerable<TaskItem>> GetTasksByPriorityAsync(TaskPriority priority);

    /// <summary>
    /// Obtiene tareas que están próximas a vencer
    /// </summary>
    /// <param name="days">Número de días para considerar como "próximo a vencer"</param>
    /// <returns>Lista de tareas próximas a vencer</returns>
    Task<IEnumerable<TaskItem>> GetTasksDueSoonAsync(int days = 7);

    /// <summary>
    /// Obtiene tareas vencidas (que han pasado su fecha límite)
    /// </summary>
    /// <returns>Lista de tareas vencidas</returns>
    Task<IEnumerable<TaskItem>> GetOverdueTasksAsync();

    /// <summary>
    /// Crea una nueva tarea en el sistema
    /// </summary>
    /// <param name="task">Datos de la tarea a crear</param>
    /// <returns>La tarea creada con su ID asignado</returns>
    Task<TaskItem> CreateTaskAsync(TaskItem task);

    /// <summary>
    /// Actualiza una tarea existente
    /// </summary>
    /// <param name="task">Datos actualizados de la tarea</param>
    /// <returns>La tarea actualizada</returns>
    Task<TaskItem> UpdateTaskAsync(TaskItem task);

    /// <summary>
    /// Actualiza el progreso de una tarea
    /// </summary>
    /// <param name="taskId">ID de la tarea</param>
    /// <param name="progressPercentage">Nuevo porcentaje de progreso (0-100)</param>
    /// <returns>La tarea actualizada</returns>
    Task<TaskItem> UpdateTaskProgressAsync(int taskId, int progressPercentage);

    /// <summary>
    /// Cambia el estado de una tarea
    /// </summary>
    /// <param name="taskId">ID de la tarea</param>
    /// <param name="newStatus">Nuevo estado de la tarea</param>
    /// <returns>La tarea actualizada</returns>
    Task<TaskItem> ChangeTaskStatusAsync(int taskId, Domain.Enums.TaskStatus newStatus);

    /// <summary>
    /// Asigna una tarea a un usuario
    /// </summary>
    /// <param name="taskId">ID de la tarea</param>
    /// <param name="userId">ID del usuario a asignar</param>
    /// <returns>La tarea actualizada</returns>
    Task<TaskItem> AssignTaskToUserAsync(int taskId, int userId);

    /// <summary>
    /// Marca una tarea como completada
    /// </summary>
    /// <param name="taskId">ID de la tarea a completar</param>
    /// <returns>La tarea marcada como completada</returns>
    Task<TaskItem> CompleteTaskAsync(int taskId);

    /// <summary>
    /// Elimina una tarea del sistema (soft delete)
    /// </summary>
    /// <param name="id">ID de la tarea a eliminar</param>
    /// <returns>True si se eliminó correctamente</returns>
    Task<bool> DeleteTaskAsync(int id);

    /// <summary>
    /// Busca tareas por texto en título o descripción
    /// </summary>
    /// <param name="searchTerm">Término de búsqueda</param>
    /// <returns>Lista de tareas que coinciden con la búsqueda</returns>
    Task<IEnumerable<TaskItem>> SearchTasksAsync(string searchTerm);

    /// <summary>
    /// Obtiene estadísticas generales de tareas
    /// </summary>
    /// <returns>Objeto con estadísticas de tareas</returns>
    Task<TaskStatistics> GetTaskStatisticsAsync();
}

/// <summary>
/// Clase para encapsular estadísticas de tareas
/// </summary>
public class TaskStatistics
{
    public int TotalTasks { get; set; }
    public int PendingTasks { get; set; }
    public int InProgressTasks { get; set; }
    public int CompletedTasks { get; set; }
    public int CancelledTasks { get; set; }
    public int OverdueTasks { get; set; }
    public double CompletionRate { get; set; }
    public int HighPriorityTasks { get; set; }
    public int CriticalPriorityTasks { get; set; }
}