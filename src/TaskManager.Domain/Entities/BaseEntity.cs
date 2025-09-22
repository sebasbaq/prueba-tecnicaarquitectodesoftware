namespace TaskManager.Domain.Entities;

/// <summary>
/// Entidad base que contiene propiedades comunes para todas las entidades del dominio
/// Implementa auditoría básica con fechas de creación y modificación
/// </summary>
public abstract class BaseEntity
{
    /// <summary>
    /// Identificador único de la entidad
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Fecha y hora de creación del registro
    /// Se establece automáticamente al crear la entidad
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Fecha y hora de la última modificación del registro
    /// Se actualiza automáticamente en cada cambio
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Indica si el registro está activo (soft delete)
    /// Permite "eliminar" registros sin borrarlos físicamente de la base de datos
    /// </summary>
    public bool IsActive { get; set; } = true;
}