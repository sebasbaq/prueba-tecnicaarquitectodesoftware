namespace TaskManager.Domain.Enums;

/// <summary>
/// Enumeración que define los posibles estados de una tarea
/// Según los requerimientos de la prueba técnica: Pendiente, En Progreso, Completada
/// </summary>
public enum TaskStatus
{
    /// <summary>
    /// Tarea recién creada, pendiente de iniciar
    /// </summary>
    Pending = 1,

    /// <summary>
    /// Tarea en proceso de ejecución
    /// </summary>
    InProgress = 2,

    /// <summary>
    /// Tarea finalizada exitosamente
    /// </summary>
    Completed = 3,

    /// <summary>
    /// Tarea cancelada (estado adicional para mayor funcionalidad)
    /// </summary>
    Cancelled = 4
}