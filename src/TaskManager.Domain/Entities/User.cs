namespace TaskManager.Domain.Entities;

/// <summary>
/// Entidad que representa un usuario del sistema
/// Permite asignación de tareas y gestión básica de usuarios
/// </summary>
public class User : BaseEntity
{
    /// <summary>
    /// Nombre completo del usuario (requerido)
    /// Máximo 100 caracteres
    /// </summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Dirección de correo electrónico del usuario (requerido y único)
    /// Se utiliza como identificador único para login
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Nombre de usuario para el sistema (opcional)
    /// Si no se proporciona, se puede usar el email
    /// </summary>
    public string? Username { get; set; }

    /// <summary>
    /// Departamento o área de trabajo del usuario (opcional)
    /// Útil para organización y reportes
    /// </summary>
    public string? Department { get; set; }

    /// <summary>
    /// Cargo o posición del usuario en la organización (opcional)
    /// </summary>
    public string? Position { get; set; }

    /// <summary>
    /// Número de teléfono del usuario (opcional)
    /// </summary>
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// Fecha de último acceso al sistema
    /// Se actualiza cada vez que el usuario inicia sesión
    /// </summary>
    public DateTime? LastLoginAt { get; set; }

    /// <summary>
    /// Indica si el usuario está actualmente activo en el sistema
    /// Los usuarios inactivos no pueden recibir nuevas asignaciones
    /// </summary>
    public bool IsActiveUser { get; set; } = true;

    /// <summary>
    /// Colección de tareas asignadas a este usuario
    /// Navegación hacia las tareas donde este usuario es el asignado
    /// </summary>
    public virtual ICollection<TaskItem> AssignedTasks { get; set; } = new List<TaskItem>();

    /// <summary>
    /// Obtiene el nombre para mostrar del usuario
    /// Prioriza el nombre completo, luego username, luego email
    /// </summary>
    public string DisplayName => !string.IsNullOrEmpty(FullName) ? FullName : 
                                !string.IsNullOrEmpty(Username) ? Username : Email;

    /// <summary>
    /// Cuenta el número de tareas activas asignadas al usuario
    /// Excluye tareas completadas y canceladas
    /// </summary>
    public int ActiveTasksCount => AssignedTasks?.Count(t => t.IsActive && 
                                                           t.Status != Enums.TaskStatus.Completed && 
                                                           t.Status != Enums.TaskStatus.Cancelled) ?? 0;

    /// <summary>
    /// Cuenta el número de tareas completadas por el usuario
    /// </summary>
    public int CompletedTasksCount => AssignedTasks?.Count(t => t.IsActive && 
                                                              t.Status == Enums.TaskStatus.Completed) ?? 0;

    /// <summary>
    /// Calcula el porcentaje de tareas completadas del usuario
    /// Útil para métricas de productividad
    /// </summary>
    public double CompletionRate
    {
        get
        {
            var totalTasks = AssignedTasks?.Count(t => t.IsActive) ?? 0;
            if (totalTasks == 0) return 0;
            
            var completedTasks = CompletedTasksCount;
            return Math.Round((double)completedTasks / totalTasks * 100, 2);
        }
    }

    /// <summary>
    /// Actualiza la fecha de último acceso del usuario
    /// Se debe llamar cada vez que el usuario inicia sesión
    /// </summary>
    public void UpdateLastLogin()
    {
        LastLoginAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Desactiva el usuario en el sistema
    /// Mantiene los datos pero impide nuevas asignaciones
    /// </summary>
    public void Deactivate()
    {
        IsActiveUser = false;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Reactiva el usuario en el sistema
    /// </summary>
    public void Activate()
    {
        IsActiveUser = true;
        UpdatedAt = DateTime.UtcNow;
    }
}