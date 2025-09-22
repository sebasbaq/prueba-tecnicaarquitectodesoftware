using Microsoft.EntityFrameworkCore;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;

namespace TaskManager.Infrastructure.Data;

/// <summary>
/// Contexto de base de datos principal para la aplicación TaskManager
/// Configura las entidades, relaciones y comportamientos de Entity Framework
/// </summary>
public class TaskManagerDbContext : DbContext
{
    /// <summary>
    /// Constructor que recibe las opciones de configuración del contexto
    /// </summary>
    /// <param name="options">Opciones de configuración del DbContext</param>
    public TaskManagerDbContext(DbContextOptions<TaskManagerDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// DbSet para la gestión de tareas
    /// Representa la tabla Tasks en la base de datos
    /// </summary>
    public DbSet<TaskItem> Tasks { get; set; } = null!;

    /// <summary>
    /// DbSet para la gestión de usuarios
    /// Representa la tabla Users en la base de datos
    /// </summary>
    public DbSet<User> Users { get; set; } = null!;

    /// <summary>
    /// Configuración del modelo de datos usando Fluent API
    /// Define relaciones, restricciones y configuraciones específicas
    /// </summary>
    /// <param name="modelBuilder">Constructor del modelo de Entity Framework</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuración de la entidad TaskItem
        modelBuilder.Entity<TaskItem>(entity =>
        {
            // Configuración de la tabla
            entity.ToTable("Tasks");
            entity.HasKey(t => t.Id);

            // Configuración de propiedades
            entity.Property(t => t.Title)
                .IsRequired()
                .HasMaxLength(200)
                .HasComment("Título descriptivo de la tarea");

            entity.Property(t => t.Description)
                .HasMaxLength(1000)
                .HasComment("Descripción detallada de la tarea");

            entity.Property(t => t.Status)
                .IsRequired()
                .HasConversion<int>() // Almacena el enum como entero
                .HasComment("Estado actual de la tarea");

            entity.Property(t => t.Priority)
                .IsRequired()
                .HasConversion<int>() // Almacena el enum como entero
                .HasComment("Prioridad de la tarea");

            entity.Property(t => t.DueDate)
                .HasComment("Fecha límite para completar la tarea");

            entity.Property(t => t.CompletedAt)
                .HasComment("Fecha en que se completó la tarea");

            entity.Property(t => t.Notes)
                .HasMaxLength(2000)
                .HasComment("Notas adicionales sobre la tarea");

            entity.Property(t => t.ProgressPercentage)
                .HasDefaultValue(0)
                .HasComment("Porcentaje de progreso (0-100)");

            entity.Property(t => t.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("datetime('now')")
                .HasComment("Fecha de creación del registro");

            entity.Property(t => t.UpdatedAt)
                .IsRequired()
                .HasDefaultValueSql("datetime('now')")
                .HasComment("Fecha de última actualización");

            entity.Property(t => t.IsActive)
                .IsRequired()
                .HasDefaultValue(true)
                .HasComment("Indica si el registro está activo");

            // Configuración de relaciones
            entity.HasOne(t => t.AssignedUser)
                .WithMany(u => u.AssignedTasks)
                .HasForeignKey(t => t.AssignedUserId)
                .OnDelete(DeleteBehavior.SetNull) // Si se elimina el usuario, la tarea queda sin asignar
                .HasConstraintName("FK_Tasks_Users_AssignedUserId");

            // Índices para mejorar el rendimiento
            entity.HasIndex(t => t.Status)
                .HasDatabaseName("IX_Tasks_Status");

            entity.HasIndex(t => t.Priority)
                .HasDatabaseName("IX_Tasks_Priority");

            entity.HasIndex(t => t.DueDate)
                .HasDatabaseName("IX_Tasks_DueDate");

            entity.HasIndex(t => t.AssignedUserId)
                .HasDatabaseName("IX_Tasks_AssignedUserId");

            entity.HasIndex(t => t.CreatedAt)
                .HasDatabaseName("IX_Tasks_CreatedAt");
        });

        // Configuración de la entidad User
        modelBuilder.Entity<User>(entity =>
        {
            // Configuración de la tabla
            entity.ToTable("Users");
            entity.HasKey(u => u.Id);

            // Configuración de propiedades
            entity.Property(u => u.FullName)
                .IsRequired()
                .HasMaxLength(100)
                .HasComment("Nombre completo del usuario");

            entity.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(255)
                .HasComment("Dirección de correo electrónico");

            entity.Property(u => u.Username)
                .HasMaxLength(50)
                .HasComment("Nombre de usuario para el sistema");

            entity.Property(u => u.Department)
                .HasMaxLength(100)
                .HasComment("Departamento o área de trabajo");

            entity.Property(u => u.Position)
                .HasMaxLength(100)
                .HasComment("Cargo o posición en la organización");

            entity.Property(u => u.PhoneNumber)
                .HasMaxLength(20)
                .HasComment("Número de teléfono");

            entity.Property(u => u.LastLoginAt)
                .HasComment("Fecha de último acceso al sistema");

            entity.Property(u => u.IsActiveUser)
                .IsRequired()
                .HasDefaultValue(true)
                .HasComment("Indica si el usuario está activo");

            entity.Property(u => u.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("datetime('now')")
                .HasComment("Fecha de creación del registro");

            entity.Property(u => u.UpdatedAt)
                .IsRequired()
                .HasDefaultValueSql("datetime('now')")
                .HasComment("Fecha de última actualización");

            entity.Property(u => u.IsActive)
                .IsRequired()
                .HasDefaultValue(true)
                .HasComment("Indica si el registro está activo");

            // Restricciones únicas
            entity.HasIndex(u => u.Email)
                .IsUnique()
                .HasDatabaseName("IX_Users_Email_Unique");

            entity.HasIndex(u => u.Username)
                .IsUnique()
                .HasDatabaseName("IX_Users_Username_Unique")
                .HasFilter("Username IS NOT NULL"); // Índice único solo para valores no nulos

            // Índices para mejorar el rendimiento
            entity.HasIndex(u => u.Department)
                .HasDatabaseName("IX_Users_Department");

            entity.HasIndex(u => u.IsActiveUser)
                .HasDatabaseName("IX_Users_IsActiveUser");
        });

        // Datos semilla para desarrollo y pruebas
        SeedData(modelBuilder);
    }

    /// <summary>
    /// Configura datos iniciales para desarrollo y pruebas
    /// Incluye usuarios de ejemplo y tareas de muestra
    /// </summary>
    /// <param name="modelBuilder">Constructor del modelo</param>
    private static void SeedData(ModelBuilder modelBuilder)
    {
        // Usuarios de ejemplo
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                FullName = "Juan Pérez",
                Email = "juan.perez@taskmanager.com",
                Username = "jperez",
                Department = "Desarrollo",
                Position = "Desarrollador Senior",
                PhoneNumber = "+57 300 123 4567",
                IsActiveUser = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new User
            {
                Id = 2,
                FullName = "María García",
                Email = "maria.garcia@taskmanager.com",
                Username = "mgarcia",
                Department = "Diseño",
                Position = "Diseñadora UX/UI",
                PhoneNumber = "+57 301 234 5678",
                IsActiveUser = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new User
            {
                Id = 3,
                FullName = "Carlos Rodríguez",
                Email = "carlos.rodriguez@taskmanager.com",
                Username = "crodriguez",
                Department = "Gestión de Proyectos",
                Position = "Project Manager",
                PhoneNumber = "+57 302 345 6789",
                IsActiveUser = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        );

        // Tareas de ejemplo
        modelBuilder.Entity<TaskItem>().HasData(
            new TaskItem
            {
                Id = 1,
                Title = "Implementar autenticación de usuarios",
                Description = "Desarrollar el sistema de login y registro de usuarios con JWT",
                Status = Domain.Enums.TaskStatus.InProgress,
                Priority = TaskPriority.High,
                DueDate = DateTime.UtcNow.AddDays(7),
                AssignedUserId = 1,
                ProgressPercentage = 60,
                Notes = "Ya se completó la configuración básica de JWT",
                CreatedAt = DateTime.UtcNow.AddDays(-3),
                UpdatedAt = DateTime.UtcNow.AddHours(-2)
            },
            new TaskItem
            {
                Id = 2,
                Title = "Diseñar interfaz de dashboard",
                Description = "Crear mockups y prototipos para el dashboard principal",
                Status = Domain.Enums.TaskStatus.Completed,
                Priority = TaskPriority.Medium,
                DueDate = DateTime.UtcNow.AddDays(-1),
                CompletedAt = DateTime.UtcNow.AddDays(-1),
                AssignedUserId = 2,
                ProgressPercentage = 100,
                Notes = "Diseño aprobado por el cliente",
                CreatedAt = DateTime.UtcNow.AddDays(-5),
                UpdatedAt = DateTime.UtcNow.AddDays(-1)
            },
            new TaskItem
            {
                Id = 3,
                Title = "Planificar sprint de desarrollo",
                Description = "Organizar las tareas del próximo sprint y asignar recursos",
                Status = Domain.Enums.TaskStatus.Pending,
                Priority = TaskPriority.High,
                DueDate = DateTime.UtcNow.AddDays(2),
                AssignedUserId = 3,
                ProgressPercentage = 0,
                Notes = "Pendiente de reunión con el equipo",
                CreatedAt = DateTime.UtcNow.AddDays(-1),
                UpdatedAt = DateTime.UtcNow.AddDays(-1)
            },
            new TaskItem
            {
                Id = 4,
                Title = "Optimizar consultas de base de datos",
                Description = "Revisar y optimizar las consultas más lentas del sistema",
                Status = Domain.Enums.TaskStatus.Pending,
                Priority = TaskPriority.Low,
                DueDate = DateTime.UtcNow.AddDays(14),
                AssignedUserId = 1,
                ProgressPercentage = 0,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new TaskItem
            {
                Id = 5,
                Title = "Implementar notificaciones push",
                Description = "Desarrollar sistema de notificaciones en tiempo real con SignalR",
                Status = Domain.Enums.TaskStatus.InProgress,
                Priority = TaskPriority.Medium,
                DueDate = DateTime.UtcNow.AddDays(10),
                AssignedUserId = 1,
                ProgressPercentage = 25,
                Notes = "Configuración inicial de SignalR completada",
                CreatedAt = DateTime.UtcNow.AddDays(-2),
                UpdatedAt = DateTime.UtcNow.AddHours(-4)
            }
        );
    }

    /// <summary>
    /// Sobrescribe SaveChanges para actualizar automáticamente las fechas de auditoría
    /// </summary>
    public override int SaveChanges()
    {
        UpdateAuditFields();
        return base.SaveChanges();
    }

    /// <summary>
    /// Sobrescribe SaveChangesAsync para actualizar automáticamente las fechas de auditoría
    /// </summary>
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        UpdateAuditFields();
        return await base.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Actualiza automáticamente los campos de auditoría (CreatedAt, UpdatedAt)
    /// Se ejecuta antes de guardar cambios en la base de datos
    /// </summary>
    private void UpdateAuditFields()
    {
        var entries = ChangeTracker.Entries<BaseEntity>();

        foreach (var entry in entries)
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                    break;

                case EntityState.Modified:
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                    // Evitar que se modifique CreatedAt
                    entry.Property(e => e.CreatedAt).IsModified = false;
                    break;
            }
        }
    }
}