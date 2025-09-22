namespace TaskManager.Domain.Enums;

/// <summary>
/// Enumeración que define los niveles de prioridad de una tarea
/// Permite organizar y filtrar tareas por importancia
/// </summary>
public enum TaskPriority
{
    /// <summary>
    /// Prioridad baja - tareas que pueden esperar
    /// </summary>
    Low = 1,

    /// <summary>
    /// Prioridad media - tareas normales
    /// </summary>
    Medium = 2,

    /// <summary>
    /// Prioridad alta - tareas importantes
    /// </summary>
    High = 3,

    /// <summary>
    /// Prioridad crítica - tareas urgentes
    /// </summary>
    Critical = 4
}