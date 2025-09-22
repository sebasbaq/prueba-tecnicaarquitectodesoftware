using Microsoft.EntityFrameworkCore;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;
using TaskManager.Infrastructure.Data;

namespace TaskManager.Infrastructure.Services;

/// <summary>
/// Implementación del servicio de gestión de tareas
/// Proporciona operaciones CRUD completas con validaciones de negocio
/// </summary>
public class TaskService : ITaskService
{
    private readonly TaskManagerDbContext _context;

    public TaskService(TaskManagerDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    /// <summary>
    /// Obtiene todas las tareas activas del sistema con información del usuario asignado
    /// </summary>
    public async Task<IEnumerable<TaskItem>> GetAllTasksAsync()
    {
        return await _context.Tasks
            .Where(t => t.IsActive)
            .Include(t => t.AssignedUser)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
    }

    /// <summary>
    /// Obtiene una tarea específica por su ID incluyendo información del usuario
    /// </summary>
    public async Task<TaskItem?> GetTaskByIdAsync(int id)
    {
        return await _context.Tasks
            .Include(t => t.AssignedUser)
            .FirstOrDefaultAsync(t => t.Id == id && t.IsActive);
    }

    /// <summary>
    /// Obtiene tareas filtradas por estado específico
    /// </summary>
    public async Task<IEnumerable<TaskItem>> GetTasksByStatusAsync(Domain.Enums.TaskStatus status)
    {
        return await _context.Tasks
            .Where(t => t.IsActive && t.Status == status)
            .Include(t => t.AssignedUser)
            .OrderByDescending(t => t.UpdatedAt)
            .ToListAsync();
    }

    /// <summary>
    /// Obtiene todas las tareas asignadas a un usuario específico
    /// </summary>
    public async Task<IEnumerable<TaskItem>> GetTasksByUserAsync(int userId)
    {
        return await _context.Tasks
            .Where(t => t.IsActive && t.AssignedUserId == userId)
            .Include(t => t.AssignedUser)
            .OrderByDescending(t => t.Priority)
            .ThenBy(t => t.DueDate)
            .ToListAsync();
    }

    /// <summary>
    /// Obtiene tareas filtradas por nivel de prioridad
    /// </summary>
    public async Task<IEnumerable<TaskItem>> GetTasksByPriorityAsync(TaskPriority priority)
    {
        return await _context.Tasks
            .Where(t => t.IsActive && t.Priority == priority)
            .Include(t => t.AssignedUser)
            .OrderBy(t => t.DueDate)
            .ToListAsync();
    }

    /// <summary>
    /// Obtiene tareas que vencen en los próximos días especificados
    /// </summary>
    public async Task<IEnumerable<TaskItem>> GetTasksDueSoonAsync(int days = 7)
    {
        var cutoffDate = DateTime.UtcNow.AddDays(days);
        
        return await _context.Tasks
            .Where(t => t.IsActive && 
                       t.DueDate.HasValue && 
                       t.DueDate <= cutoffDate && 
                       t.DueDate >= DateTime.UtcNow &&
                       t.Status != Domain.Enums.TaskStatus.Completed)
            .Include(t => t.AssignedUser)
            .OrderBy(t => t.DueDate)
            .ToListAsync();
    }

    /// <summary>
    /// Obtiene todas las tareas que han pasado su fecha límite
    /// </summary>
    public async Task<IEnumerable<TaskItem>> GetOverdueTasksAsync()
    {
        return await _context.Tasks
            .Where(t => t.IsActive && 
                       t.DueDate.HasValue && 
                       t.DueDate < DateTime.UtcNow &&
                       t.Status != Domain.Enums.TaskStatus.Completed)
            .Include(t => t.AssignedUser)
            .OrderBy(t => t.DueDate)
            .ToListAsync();
    }

    /// <summary>
    /// Crea una nueva tarea con validaciones de negocio
    /// </summary>
    public async Task<TaskItem> CreateTaskAsync(TaskItem task)
    {
        // Validaciones de negocio
        ValidateTask(task);

        // Establecer valores por defecto
        task.CreatedAt = DateTime.UtcNow;
        task.UpdatedAt = DateTime.UtcNow;
        task.IsActive = true;

        // Validar que el usuario asignado existe si se especifica
        if (task.AssignedUserId.HasValue)
        {
            var userExists = await _context.Users
                .AnyAsync(u => u.Id == task.AssignedUserId.Value && u.IsActiveUser);
            
            if (!userExists)
                throw new ArgumentException($"El usuario con ID {task.AssignedUserId} no existe o no está activo");
        }

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();

        // Recargar la tarea con información del usuario
        return await GetTaskByIdAsync(task.Id) ?? task;
    }

    /// <summary>
    /// Actualiza una tarea existente con validaciones
    /// </summary>
    public async Task<TaskItem> UpdateTaskAsync(TaskItem task)
    {
        var existingTask = await _context.Tasks.FindAsync(task.Id);
        if (existingTask == null || !existingTask.IsActive)
            throw new ArgumentException($"La tarea con ID {task.Id} no existe o no está activa");

        // Validaciones de negocio
        ValidateTask(task);

        // Validar que el usuario asignado existe si se especifica
        if (task.AssignedUserId.HasValue)
        {
            var userExists = await _context.Users
                .AnyAsync(u => u.Id == task.AssignedUserId.Value && u.IsActiveUser);
            
            if (!userExists)
                throw new ArgumentException($"El usuario con ID {task.AssignedUserId} no existe o no está activo");
        }

        // Actualizar propiedades
        existingTask.Title = task.Title;
        existingTask.Description = task.Description;
        existingTask.Status = task.Status;
        existingTask.Priority = task.Priority;
        existingTask.DueDate = task.DueDate;
        existingTask.AssignedUserId = task.AssignedUserId;
        existingTask.Notes = task.Notes;
        existingTask.ProgressPercentage = task.ProgressPercentage;
        existingTask.UpdatedAt = DateTime.UtcNow;

        // Si se marca como completada, establecer fecha de finalización
        if (task.Status == Domain.Enums.TaskStatus.Completed && existingTask.CompletedAt == null)
        {
            existingTask.CompletedAt = DateTime.UtcNow;
            existingTask.ProgressPercentage = 100;
        }

        await _context.SaveChangesAsync();

        // Recargar la tarea con información del usuario
        return await GetTaskByIdAsync(task.Id) ?? existingTask;
    }

    /// <summary>
    /// Actualiza el progreso de una tarea específica
    /// </summary>
    public async Task<TaskItem> UpdateTaskProgressAsync(int taskId, int progressPercentage)
    {
        var task = await _context.Tasks.FindAsync(taskId);
        if (task == null || !task.IsActive)
            throw new ArgumentException($"La tarea con ID {taskId} no existe o no está activa");

        // Usar el método de la entidad para validar y actualizar el progreso
        task.UpdateProgress(progressPercentage);

        await _context.SaveChangesAsync();

        return await GetTaskByIdAsync(taskId) ?? task;
    }

    /// <summary>
    /// Cambia el estado de una tarea con validaciones de transición
    /// </summary>
    public async Task<TaskItem> ChangeTaskStatusAsync(int taskId, Domain.Enums.TaskStatus newStatus)
    {
        var task = await _context.Tasks.FindAsync(taskId);
        if (task == null || !task.IsActive)
            throw new ArgumentException($"La tarea con ID {taskId} no existe o no está activa");

        // Validar transiciones de estado válidas
        ValidateStatusTransition(task.Status, newStatus);

        task.Status = newStatus;
        task.UpdatedAt = DateTime.UtcNow;

        // Si se marca como completada, usar el método de la entidad
        if (newStatus == Domain.Enums.TaskStatus.Completed)
        {
            task.MarkAsCompleted();
        }

        await _context.SaveChangesAsync();

        return await GetTaskByIdAsync(taskId) ?? task;
    }

    /// <summary>
    /// Asigna una tarea a un usuario específico
    /// </summary>
    public async Task<TaskItem> AssignTaskToUserAsync(int taskId, int userId)
    {
        var task = await _context.Tasks.FindAsync(taskId);
        if (task == null || !task.IsActive)
            throw new ArgumentException($"La tarea con ID {taskId} no existe o no está activa");

        var userExists = await _context.Users
            .AnyAsync(u => u.Id == userId && u.IsActiveUser);
        
        if (!userExists)
            throw new ArgumentException($"El usuario con ID {userId} no existe o no está activo");

        task.AssignedUserId = userId;
        task.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return await GetTaskByIdAsync(taskId) ?? task;
    }

    /// <summary>
    /// Marca una tarea como completada
    /// </summary>
    public async Task<TaskItem> CompleteTaskAsync(int taskId)
    {
        var task = await _context.Tasks.FindAsync(taskId);
        if (task == null || !task.IsActive)
            throw new ArgumentException($"La tarea con ID {taskId} no existe o no está activa");

        task.MarkAsCompleted();

        await _context.SaveChangesAsync();

        return await GetTaskByIdAsync(taskId) ?? task;
    }

    /// <summary>
    /// Elimina una tarea del sistema (soft delete)
    /// </summary>
    public async Task<bool> DeleteTaskAsync(int id)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task == null)
            return false;

        task.IsActive = false;
        task.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Busca tareas por término en título o descripción
    /// </summary>
    public async Task<IEnumerable<TaskItem>> SearchTasksAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return await GetAllTasksAsync();

        var term = searchTerm.ToLower().Trim();

        return await _context.Tasks
            .Where(t => t.IsActive && 
                       (t.Title.ToLower().Contains(term) || 
                        (t.Description != null && t.Description.ToLower().Contains(term))))
            .Include(t => t.AssignedUser)
            .OrderByDescending(t => t.UpdatedAt)
            .ToListAsync();
    }

    /// <summary>
    /// Obtiene estadísticas completas de tareas del sistema
    /// </summary>
    public async Task<TaskStatistics> GetTaskStatisticsAsync()
    {
        var tasks = await _context.Tasks.Where(t => t.IsActive).ToListAsync();

        var stats = new TaskStatistics
        {
            TotalTasks = tasks.Count,
            PendingTasks = tasks.Count(t => t.Status == Domain.Enums.TaskStatus.Pending),
            InProgressTasks = tasks.Count(t => t.Status == Domain.Enums.TaskStatus.InProgress),
            CompletedTasks = tasks.Count(t => t.Status == Domain.Enums.TaskStatus.Completed),
            CancelledTasks = tasks.Count(t => t.Status == Domain.Enums.TaskStatus.Cancelled),
            OverdueTasks = tasks.Count(t => t.IsOverdue),
            HighPriorityTasks = tasks.Count(t => t.Priority == TaskPriority.High),
            CriticalPriorityTasks = tasks.Count(t => t.Priority == TaskPriority.Critical)
        };

        // Calcular tasa de finalización
        if (stats.TotalTasks > 0)
        {
            stats.CompletionRate = Math.Round((double)stats.CompletedTasks / stats.TotalTasks * 100, 2);
        }

        return stats;
    }

    #region Métodos de Validación Privados

    /// <summary>
    /// Valida los datos básicos de una tarea
    /// </summary>
    private static void ValidateTask(TaskItem task)
    {
        if (string.IsNullOrWhiteSpace(task.Title))
            throw new ArgumentException("El título de la tarea es requerido");

        if (task.Title.Length > 200)
            throw new ArgumentException("El título no puede exceder 200 caracteres");

        if (!string.IsNullOrEmpty(task.Description) && task.Description.Length > 1000)
            throw new ArgumentException("La descripción no puede exceder 1000 caracteres");

        if (task.ProgressPercentage < 0 || task.ProgressPercentage > 100)
            throw new ArgumentException("El porcentaje de progreso debe estar entre 0 y 100");

        if (task.DueDate.HasValue && task.DueDate.Value < DateTime.UtcNow.Date)
            throw new ArgumentException("La fecha límite no puede ser anterior a la fecha actual");
    }

    /// <summary>
    /// Valida que la transición de estado sea válida
    /// </summary>
    private static void ValidateStatusTransition(Domain.Enums.TaskStatus currentStatus, Domain.Enums.TaskStatus newStatus)
    {
        // Definir transiciones válidas
        var validTransitions = new Dictionary<Domain.Enums.TaskStatus, Domain.Enums.TaskStatus[]>
        {
            [Domain.Enums.TaskStatus.Pending] = new[] { Domain.Enums.TaskStatus.InProgress, Domain.Enums.TaskStatus.Cancelled },
            [Domain.Enums.TaskStatus.InProgress] = new[] { Domain.Enums.TaskStatus.Completed, Domain.Enums.TaskStatus.Pending, Domain.Enums.TaskStatus.Cancelled },
            [Domain.Enums.TaskStatus.Completed] = new[] { Domain.Enums.TaskStatus.InProgress }, // Permitir reabrir tareas completadas
            [Domain.Enums.TaskStatus.Cancelled] = new[] { Domain.Enums.TaskStatus.Pending, Domain.Enums.TaskStatus.InProgress }
        };

        if (!validTransitions.ContainsKey(currentStatus) || 
            !validTransitions[currentStatus].Contains(newStatus))
        {
            throw new ArgumentException($"No se puede cambiar el estado de {currentStatus} a {newStatus}");
        }
    }

    #endregion
}