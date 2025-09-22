using TaskManager.Domain.Enums;

namespace TaskManager.Domain.Entities;

/// <summary>
/// Entidad principal que representa una tarea en el sistema
/// Contiene toda la información necesaria para gestionar tareas según los requerimientos
/// </summary>
public class TaskItem : BaseEntity
{
    /// <summary>
    /// Título descriptivo de la tarea (requerido)
    /// Máximo 200 caracteres para mantener títulos concisos
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Descripción detallada de la tarea (opcional)
    /// Permite hasta 1000 caracteres para descripciones completas
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Estado actual de la tarea
    /// Valores posibles: Pending, InProgress, Completed, Cancelled
    /// </summary>
    public Enums.TaskStatus Status { get; set; } = Enums.TaskStatus.Pending;

    /// <summary>
    /// Nivel de prioridad de la tarea
    /// Valores posibles: Low, Medium, High, Critical
    /// </summary>
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    /// <summary>
    /// Fecha límite para completar la tarea (opcional)
    /// Permite planificación y seguimiento de deadlines
    /// </summary>
    public DateTime? DueDate { get; set; }

    /// <summary>
    /// Fecha en que se completó la tarea (se establece automáticamente)
    /// Solo se asigna cuando el estado cambia a Completed
    /// </summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>
    /// Identificador del usuario asignado a la tarea (opcional)
    /// Permite asignación de tareas a usuarios específicos
    /// </summary>
    public int? AssignedUserId { get; set; }

    /// <summary>
    /// Navegación hacia el usuario asignado
    /// Relación opcional con la entidad User
    /// </summary>
    public virtual User? AssignedUser { get; set; }

    /// <summary>
    /// Notas adicionales o comentarios sobre la tarea
    /// Campo de texto libre para información complementaria
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Porcentaje de progreso de la tarea (0-100)
    /// Permite seguimiento granular del avance
    /// </summary>
    public int ProgressPercentage { get; set; } = 0;

    /// <summary>
    /// Método para marcar la tarea como completada
    /// Actualiza el estado y establece la fecha de finalización
    /// </summary>
    public void MarkAsCompleted()
    {
        Status = Enums.TaskStatus.Completed;
        CompletedAt = DateTime.UtcNow;
        ProgressPercentage = 100;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Método para actualizar el progreso de la tarea
    /// Valida que el porcentaje esté en el rango correcto
    /// </summary>
    /// <param name="percentage">Porcentaje de progreso (0-100)</param>
    public void UpdateProgress(int percentage)
    {
        if (percentage < 0 || percentage > 100)
            throw new ArgumentException("El porcentaje debe estar entre 0 y 100", nameof(percentage));

        ProgressPercentage = percentage;
        UpdatedAt = DateTime.UtcNow;

        // Si se completa al 100%, marcar como completada
        if (percentage == 100 && Status != Enums.TaskStatus.Completed)
        {
            MarkAsCompleted();
        }
        // Si está en progreso y no es 0%, cambiar estado
        else if (percentage > 0 && Status == Enums.TaskStatus.Pending)
        {
            Status = Enums.TaskStatus.InProgress;
        }
    }

    /// <summary>
    /// Verifica si la tarea está vencida
    /// Una tarea está vencida si tiene fecha límite y no está completada
    /// </summary>
    public bool IsOverdue => DueDate.HasValue && 
                            DueDate.Value < DateTime.UtcNow && 
                            Status != Enums.TaskStatus.Completed;

    /// <summary>
    /// Calcula los días restantes hasta la fecha límite
    /// Retorna null si no hay fecha límite
    /// </summary>
    public int? DaysUntilDue => DueDate?.Subtract(DateTime.UtcNow).Days;
}