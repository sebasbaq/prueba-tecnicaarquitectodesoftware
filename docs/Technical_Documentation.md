# TaskManager System - Documentación Técnica

## 📋 Índice

1. [Arquitectura del Sistema](#arquitectura-del-sistema)
2. [Tecnologías Utilizadas](#tecnologías-utilizadas)
3. [Estructura del Proyecto](#estructura-del-proyecto)
4. [Configuración del Entorno](#configuración-del-entorno)
5. [Base de Datos](#base-de-datos)
6. [API y Servicios](#api-y-servicios)
7. [Frontend y UI](#frontend-y-ui)
8. [Seguridad](#seguridad)
9. [Testing](#testing)
10. [Despliegue](#despliegue)
11. [Monitoreo y Logging](#monitoreo-y-logging)
12. [Contribución](#contribución)

---

## 🏗️ Arquitectura del Sistema

### Arquitectura General

El sistema TaskManager está construido siguiendo los principios de **Clean Architecture** y **Domain-Driven Design (DDD)**, proporcionando una separación clara de responsabilidades y alta mantenibilidad.

```
┌─────────────────────────────────────────────────────────────┐
│                    Presentation Layer                       │
│  ┌─────────────────┐  ┌─────────────────┐  ┌──────────────┐ │
│  │   Blazor Web    │  │   Web API       │  │   MVC        │ │
│  │   Components    │  │   Controllers   │  │   Controllers│ │
│  └─────────────────┘  └─────────────────┘  └──────────────┘ │
└─────────────────────────────────────────────────────────────┘
                                │
┌─────────────────────────────────────────────────────────────┐
│                   Application Layer                         │
│  ┌─────────────────┐  ┌─────────────────┐  ┌──────────────┐ │
│  │   Use Cases     │  │   DTOs          │  │   Validators │ │
│  │   (CQRS)        │  │   Mappings      │  │   Behaviors  │ │
│  └─────────────────┘  └─────────────────┘  └──────────────┘ │
└─────────────────────────────────────────────────────────────┘
                                │
┌─────────────────────────────────────────────────────────────┐
│                    Domain Layer                             │
│  ┌─────────────────┐  ┌─────────────────┐  ┌──────────────┐ │
│  │   Entities      │  │   Value Objects │  │   Domain     │ │
│  │   Aggregates    │  │   Enums         │  │   Services   │ │
│  └─────────────────┘  └─────────────────┘  └──────────────┘ │
└─────────────────────────────────────────────────────────────┘
                                │
┌─────────────────────────────────────────────────────────────┐
│                 Infrastructure Layer                        │
│  ┌─────────────────┐  ┌─────────────────┐  ┌──────────────┐ │
│  │   Data Access   │  │   External      │  │   Cross      │ │
│  │   (EF Core)     │  │   Services      │  │   Cutting    │ │
│  └─────────────────┘  └─────────────────┘  └──────────────┘ │
└─────────────────────────────────────────────────────────────┘
```

### Principios Arquitectónicos

1. **Separation of Concerns**: Cada capa tiene responsabilidades específicas
2. **Dependency Inversion**: Las dependencias apuntan hacia el dominio
3. **Single Responsibility**: Cada clase tiene una única razón para cambiar
4. **Open/Closed**: Abierto para extensión, cerrado para modificación
5. **Interface Segregation**: Interfaces específicas y cohesivas

### Patrones Implementados

- **CQRS (Command Query Responsibility Segregation)**: Separación de comandos y consultas
- **Repository Pattern**: Abstracción del acceso a datos
- **Unit of Work**: Gestión de transacciones
- **Factory Pattern**: Creación de objetos complejos
- **Observer Pattern**: Notificaciones y eventos
- **Strategy Pattern**: Algoritmos intercambiables

---

## 🛠️ Tecnologías Utilizadas

### Backend

| Tecnología | Versión | Propósito |
|------------|---------|-----------|
| **.NET Core** | 8.0+ | Framework principal |
| **ASP.NET Core** | 8.0+ | Web API y MVC |
| **Blazor Server** | 8.0+ | UI Components |
| **Entity Framework Core** | 8.0+ | ORM y Data Access |
| **MediatR** | 12.0+ | CQRS y Mediator Pattern |
| **AutoMapper** | 12.0+ | Object-to-Object Mapping |
| **FluentValidation** | 11.0+ | Validación de modelos |
| **Serilog** | 3.0+ | Logging estructurado |
| **xUnit** | 2.4+ | Testing framework |
| **Moq** | 4.20+ | Mocking framework |

### Frontend

| Tecnología | Versión | Propósito |
|------------|---------|-----------|
| **Blazor Components** | 8.0+ | UI Framework |
| **Bootstrap** | 5.3+ | CSS Framework |
| **Chart.js** | 4.0+ | Gráficos interactivos |
| **SignalR** | 8.0+ | Comunicación en tiempo real |
| **JavaScript Interop** | - | Integración JS |

### Base de Datos

| Tecnología | Versión | Propósito |
|------------|---------|-----------|
| **SQLite** | 3.40+ | Base de datos (desarrollo) |
| **SQL Server** | 2019+ | Base de datos (producción) |
| **Redis** | 7.0+ | Cache distribuido (opcional) |

### Herramientas de Desarrollo

| Herramienta | Propósito |
|-------------|-----------|
| **Visual Studio 2022** | IDE principal |
| **Visual Studio Code** | Editor alternativo |
| **Git** | Control de versiones |
| **Docker** | Containerización |
| **Swagger/OpenAPI** | Documentación de API |
| **Postman** | Testing de API |

---

## 📁 Estructura del Proyecto

```
TaskManager.Solution/
├── src/
│   ├── TaskManager.Domain/              # Capa de Dominio
│   │   ├── Entities/                    # Entidades del dominio
│   │   │   ├── BaseEntity.cs
│   │   │   ├── User.cs
│   │   │   ├── TaskItem.cs
│   │   │   ├── TaskComment.cs
│   │   │   └── TaskAttachment.cs
│   │   ├── Enums/                       # Enumeraciones
│   │   │   ├── TaskStatus.cs
│   │   │   ├── TaskPriority.cs
│   │   │   └── UserRole.cs
│   │   ├── ValueObjects/                # Objetos de valor
│   │   └── Interfaces/                  # Interfaces del dominio
│   │
│   ├── TaskManager.Application/         # Capa de Aplicación
│   │   ├── Interfaces/                  # Interfaces de servicios
│   │   │   ├── ITaskService.cs
│   │   │   ├── IUserService.cs
│   │   │   └── INotificationService.cs
│   │   ├── DTOs/                        # Data Transfer Objects
│   │   │   ├── TaskDto.cs
│   │   │   ├── UserDto.cs
│   │   │   └── CreateTaskDto.cs
│   │   ├── Commands/                    # CQRS Commands
│   │   ├── Queries/                     # CQRS Queries
│   │   ├── Validators/                  # FluentValidation
│   │   ├── Mappings/                    # AutoMapper Profiles
│   │   └── Behaviors/                   # MediatR Behaviors
│   │
│   ├── TaskManager.Infrastructure/      # Capa de Infraestructura
│   │   ├── Data/                        # Contexto de datos
│   │   │   ├── TaskManagerDbContext.cs
│   │   │   ├── Configurations/          # Entity Configurations
│   │   │   └── Migrations/              # EF Migrations
│   │   ├── Repositories/                # Implementación de repositorios
│   │   │   ├── TaskRepository.cs
│   │   │   ├── UserRepository.cs
│   │   │   └── UnitOfWork.cs
│   │   ├── Services/                    # Servicios de infraestructura
│   │   │   ├── TaskService.cs
│   │   │   ├── EmailService.cs
│   │   │   └── FileService.cs
│   │   └── External/                    # Servicios externos
│   │
│   ├── TaskManager.Web/                 # Aplicación Web (Blazor)
│   │   ├── Components/                  # Blazor Components
│   │   │   ├── Pages/                   # Páginas principales
│   │   │   ├── Shared/                  # Componentes compartidos
│   │   │   └── Layout/                  # Layouts
│   │   ├── wwwroot/                     # Archivos estáticos
│   │   │   ├── css/                     # Estilos CSS
│   │   │   ├── js/                      # JavaScript
│   │   │   └── images/                  # Imágenes
│   │   ├── Services/                    # Servicios del cliente
│   │   ├── Models/                      # ViewModels
│   │   └── Program.cs                   # Punto de entrada
│   │
│   └── TaskManager.API/                 # Web API (opcional)
│       ├── Controllers/                 # API Controllers
│       ├── Middleware/                  # Middleware personalizado
│       ├── Filters/                     # Action Filters
│       └── Program.cs                   # Configuración API
│
├── tests/                               # Pruebas
│   ├── TaskManager.UnitTests/           # Pruebas unitarias
│   │   ├── Services/                    # Tests de servicios
│   │   ├── Controllers/                 # Tests de controladores
│   │   └── Domain/                      # Tests del dominio
│   ├── TaskManager.IntegrationTests/    # Pruebas de integración
│   └── TaskManager.E2ETests/            # Pruebas end-to-end
│
├── scripts/                             # Scripts de utilidad
│   ├── database/                        # Scripts de BD
│   ├── deployment/                      # Scripts de despliegue
│   └── maintenance/                     # Scripts de mantenimiento
│
├── docs/                                # Documentación
│   ├── API_Documentation.md
│   ├── User_Guide.md
│   ├── Technical_Documentation.md
│   └── images/                          # Imágenes de documentación
│
├── .gitignore                           # Archivos ignorados por Git
├── README.md                            # Documentación principal
├── TaskManager.sln                      # Solución de Visual Studio
└── docker-compose.yml                   # Configuración Docker
```

---

## ⚙️ Configuración del Entorno

### Requisitos Previos

1. **.NET 8.0 SDK** o superior
2. **Visual Studio 2022** (17.8+) o **Visual Studio Code**
3. **Git** para control de versiones
4. **SQL Server** (opcional, para producción)

### Instalación Local

#### 1. Clonar el Repositorio

```bash
git clone https://github.com/empresa/taskmanager-system.git
cd taskmanager-system
```

#### 2. Restaurar Dependencias

```bash
dotnet restore
```

#### 3. Configurar Base de Datos

**Opción A: SQLite (Desarrollo)**
```bash
# La base de datos se crea automáticamente
dotnet ef database update --project src/TaskManager.Infrastructure
```

**Opción B: SQL Server (Producción)**
```bash
# Actualizar connection string en appsettings.json
dotnet ef database update --project src/TaskManager.Infrastructure
```

#### 4. Ejecutar Aplicación

```bash
# Desde la raíz del proyecto
dotnet run --project src/TaskManager.Web

# O desde Visual Studio: F5
```

#### 5. Acceder a la Aplicación

- **Web App**: https://localhost:7000
- **API**: https://localhost:7000/api
- **Swagger**: https://localhost:7000/swagger

### Configuración de Desarrollo

#### appsettings.Development.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=taskmanager.db",
    "SqlServerConnection": "Server=(localdb)\\mssqllocaldb;Database=TaskManagerDb;Trusted_Connection=true;MultipleActiveResultSets=true"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "Microsoft.EntityFrameworkCore": "Information"
    }
  },
  "JwtSettings": {
    "SecretKey": "your-super-secret-key-for-development-only",
    "Issuer": "TaskManager",
    "Audience": "TaskManager-Users",
    "ExpirationMinutes": 60
  },
  "EmailSettings": {
    "SmtpServer": "localhost",
    "SmtpPort": 587,
    "EnableSsl": false,
    "Username": "",
    "Password": ""
  }
}
```

### Variables de Entorno

```bash
# Configuración de base de datos
TASKMANAGER_DB_CONNECTION="Data Source=taskmanager.db"

# Configuración JWT
TASKMANAGER_JWT_SECRET="your-production-secret-key"
TASKMANAGER_JWT_ISSUER="TaskManager"

# Configuración de email
TASKMANAGER_SMTP_SERVER="smtp.gmail.com"
TASKMANAGER_SMTP_PORT="587"
TASKMANAGER_SMTP_USERNAME="your-email@gmail.com"
TASKMANAGER_SMTP_PASSWORD="your-app-password"

# Configuración de logging
TASKMANAGER_LOG_LEVEL="Information"
```

---

## 🗄️ Base de Datos

### Modelo de Datos

#### Diagrama ER

```
┌─────────────────┐       ┌─────────────────┐
│      Users      │       │    TaskItems    │
├─────────────────┤       ├─────────────────┤
│ Id (PK)         │◄─────┐│ Id (PK)         │
│ FullName        │      ││ Title           │
│ Email           │      ││ Description     │
│ Username        │      ││ Status          │
│ PasswordHash    │      ││ Priority        │
│ Departamento    │      ││ DueDate         │
│ IsActive        │      ││ AssignedUserId  │
│ CreatedAt       │      ││ CreatedById     │
│ UpdatedAt       │      ││ CreatedAt       │
│ LastLoginDate   │      ││ UpdatedAt       │
└─────────────────┘      ││ IsActive        │
                         │└─────────────────┘
                         │
                         │┌─────────────────┐
                         ││  TaskComments   │
                         │├─────────────────┤
                         ││ Id (PK)         │
                         ││ TaskId (FK)     │
                         ││ UserId (FK)     │
                         ││ Content         │
                         ││ CreatedAt       │
                         ││ IsActive        │
                         │└─────────────────┘
                         │
                         │┌─────────────────┐
                         ││ TaskAttachments │
                         │├─────────────────┤
                         ││ Id (PK)         │
                         ││ TaskId (FK)     │
                         ││ FileName        │
                         ││ FileSize        │
                         ││ ContentType     │
                         ││ FilePath        │
                         ││ UploadedAt      │
                         ││ IsActive        │
                         │└─────────────────┘
                         │
                         └┌─────────────────┐
                          │   TaskHistory   │
                          ├─────────────────┤
                          │ Id (PK)         │
                          │ TaskId (FK)     │
                          │ UserId (FK)     │
                          │ Action          │
                          │ OldValue        │
                          │ NewValue        │
                          │ CreatedAt       │
                          └─────────────────┘
```

### Entidades Principales

#### User Entity

```csharp
public class User : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Departamento { get; set; } = string.Empty;
    public DateTime? LastLoginDate { get; set; }
    
    // Navigation Properties
    public virtual ICollection<TaskItem> AssignedTasks { get; set; } = new List<TaskItem>();
    public virtual ICollection<TaskItem> CreatedTasks { get; set; } = new List<TaskItem>();
    public virtual ICollection<TaskComment> Comments { get; set; } = new List<TaskComment>();
}
```

#### TaskItem Entity

```csharp
public class TaskItem : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TaskStatus Status { get; set; } = TaskStatus.Pending;
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public DateTime? DueDate { get; set; }
    public int? AssignedUserId { get; set; }
    public int CreatedById { get; set; }
    
    // Navigation Properties
    public virtual User? AssignedUser { get; set; }
    public virtual User CreatedBy { get; set; } = null!;
    public virtual ICollection<TaskComment> Comments { get; set; } = new List<TaskComment>();
    public virtual ICollection<TaskAttachment> Attachments { get; set; } = new List<TaskAttachment>();
    public virtual ICollection<TaskHistory> History { get; set; } = new List<TaskHistory>();
}
```

### Configuración de Entity Framework

#### DbContext Configuration

```csharp
public class TaskManagerDbContext : DbContext
{
    public TaskManagerDbContext(DbContextOptions<TaskManagerDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<TaskItem> TaskItems { get; set; }
    public DbSet<TaskComment> TaskComments { get; set; }
    public DbSet<TaskAttachment> TaskAttachments { get; set; }
    public DbSet<TaskHistory> TaskHistory { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Aplicar configuraciones
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TaskManagerDbContext).Assembly);
        
        // Configuraciones globales
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            // Configurar propiedades de auditoría
            if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
            {
                modelBuilder.Entity(entityType.ClrType)
                    .Property<DateTime>("CreatedAt")
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");
                    
                modelBuilder.Entity(entityType.ClrType)
                    .Property<DateTime>("UpdatedAt")
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");
            }
        }
    }
}
```

#### Entity Configurations

```csharp
public class TaskItemConfiguration : IEntityTypeConfiguration<TaskItem>
{
    public void Configure(EntityTypeBuilder<TaskItem> builder)
    {
        builder.ToTable("TaskItems");
        
        builder.HasKey(t => t.Id);
        
        builder.Property(t => t.Title)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.Property(t => t.Description)
            .HasMaxLength(2000);
            
        builder.Property(t => t.Status)
            .HasConversion<int>();
            
        builder.Property(t => t.Priority)
            .HasConversion<int>();
            
        // Relaciones
        builder.HasOne(t => t.AssignedUser)
            .WithMany(u => u.AssignedTasks)
            .HasForeignKey(t => t.AssignedUserId)
            .OnDelete(DeleteBehavior.SetNull);
            
        builder.HasOne(t => t.CreatedBy)
            .WithMany(u => u.CreatedTasks)
            .HasForeignKey(t => t.CreatedById)
            .OnDelete(DeleteBehavior.Restrict);
            
        // Índices
        builder.HasIndex(t => t.Status);
        builder.HasIndex(t => t.Priority);
        builder.HasIndex(t => t.DueDate);
        builder.HasIndex(t => t.AssignedUserId);
        builder.HasIndex(t => t.CreatedById);
    }
}
```

### Migraciones

#### Crear Nueva Migración

```bash
# Agregar nueva migración
dotnet ef migrations add NombreDeLaMigracion --project src/TaskManager.Infrastructure

# Aplicar migración
dotnet ef database update --project src/TaskManager.Infrastructure

# Revertir migración
dotnet ef database update PreviousMigrationName --project src/TaskManager.Infrastructure
```

#### Script de Migración

```bash
# Generar script SQL
dotnet ef migrations script --project src/TaskManager.Infrastructure --output migration.sql
```

---

## 🔌 API y Servicios

### Arquitectura de Servicios

#### Service Layer Pattern

```csharp
// Interface
public interface ITaskService
{
    Task<IEnumerable<TaskDto>> GetAllTasksAsync();
    Task<TaskDto?> GetTaskByIdAsync(int id);
    Task<TaskDto> CreateTaskAsync(CreateTaskDto createTaskDto);
    Task<TaskDto> UpdateTaskAsync(int id, UpdateTaskDto updateTaskDto);
    Task<bool> DeleteTaskAsync(int id);
    Task<TaskDto> ChangeTaskStatusAsync(int id, TaskStatus status);
    Task<TaskDto> AssignTaskToUserAsync(int taskId, int userId);
    Task<TaskDto> CompleteTaskAsync(int id);
    Task<IEnumerable<TaskDto>> SearchTasksAsync(string searchTerm);
    Task<TaskStatistics> GetTaskStatisticsAsync();
}

// Implementation
public class TaskService : ITaskService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<TaskService> _logger;

    public TaskService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<TaskService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<IEnumerable<TaskDto>> GetAllTasksAsync()
    {
        try
        {
            var tasks = await _unitOfWork.Tasks.GetAllAsync();
            return _mapper.Map<IEnumerable<TaskDto>>(tasks);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all tasks");
            throw;
        }
    }
    
    // ... más implementaciones
}
```

### CQRS Implementation

#### Command Pattern

```csharp
// Command
public class CreateTaskCommand : IRequest<TaskDto>
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TaskPriority Priority { get; set; }
    public DateTime? DueDate { get; set; }
    public int? AssignedUserId { get; set; }
    public int CreatedById { get; set; }
}

// Command Handler
public class CreateTaskCommandHandler : IRequestHandler<CreateTaskCommand, TaskDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IValidator<CreateTaskCommand> _validator;

    public CreateTaskCommandHandler(
        IUnitOfWork unitOfWork, 
        IMapper mapper, 
        IValidator<CreateTaskCommand> validator)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _validator = validator;
    }

    public async Task<TaskDto> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
    {
        // Validar comando
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        // Crear entidad
        var taskItem = _mapper.Map<TaskItem>(request);
        
        // Guardar en repositorio
        await _unitOfWork.Tasks.AddAsync(taskItem);
        await _unitOfWork.SaveChangesAsync();

        // Retornar DTO
        return _mapper.Map<TaskDto>(taskItem);
    }
}
```

#### Query Pattern

```csharp
// Query
public class GetTasksQuery : IRequest<PagedResult<TaskDto>>
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public TaskStatus? Status { get; set; }
    public TaskPriority? Priority { get; set; }
    public int? AssignedUserId { get; set; }
    public string? SearchTerm { get; set; }
}

// Query Handler
public class GetTasksQueryHandler : IRequestHandler<GetTasksQuery, PagedResult<TaskDto>>
{
    private readonly ITaskRepository _taskRepository;
    private readonly IMapper _mapper;

    public GetTasksQueryHandler(ITaskRepository taskRepository, IMapper mapper)
    {
        _taskRepository = taskRepository;
        _mapper = mapper;
    }

    public async Task<PagedResult<TaskDto>> Handle(GetTasksQuery request, CancellationToken cancellationToken)
    {
        var tasks = await _taskRepository.GetPagedAsync(
            page: request.Page,
            pageSize: request.PageSize,
            status: request.Status,
            priority: request.Priority,
            assignedUserId: request.AssignedUserId,
            searchTerm: request.SearchTerm
        );

        var taskDtos = _mapper.Map<IEnumerable<TaskDto>>(tasks.Items);
        
        return new PagedResult<TaskDto>
        {
            Items = taskDtos,
            TotalCount = tasks.TotalCount,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }
}
```

### Repository Pattern

#### Generic Repository

```csharp
public interface IRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
    Task<T> AddAsync(T entity);
    Task<T> UpdateAsync(T entity);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<int> CountAsync();
    Task<PagedResult<T>> GetPagedAsync(int page, int pageSize);
}

public class Repository<T> : IRepository<T> where T : BaseEntity
{
    protected readonly TaskManagerDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(TaskManagerDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public virtual async Task<T?> GetByIdAsync(int id)
    {
        return await _dbSet.FirstOrDefaultAsync(e => e.Id == id && e.IsActive);
    }

    public virtual async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _dbSet.Where(e => e.IsActive).ToListAsync();
    }

    public virtual async Task<T> AddAsync(T entity)
    {
        entity.CreatedAt = DateTime.UtcNow;
        entity.UpdatedAt = DateTime.UtcNow;
        entity.IsActive = true;
        
        await _dbSet.AddAsync(entity);
        return entity;
    }

    // ... más implementaciones
}
```

#### Specific Repository

```csharp
public interface ITaskRepository : IRepository<TaskItem>
{
    Task<IEnumerable<TaskItem>> GetTasksByStatusAsync(TaskStatus status);
    Task<IEnumerable<TaskItem>> GetTasksByUserAsync(int userId);
    Task<IEnumerable<TaskItem>> GetOverdueTasksAsync();
    Task<IEnumerable<TaskItem>> SearchTasksAsync(string searchTerm);
    Task<TaskStatistics> GetTaskStatisticsAsync();
}

public class TaskRepository : Repository<TaskItem>, ITaskRepository
{
    public TaskRepository(TaskManagerDbContext context) : base(context) { }

    public async Task<IEnumerable<TaskItem>> GetTasksByStatusAsync(TaskStatus status)
    {
        return await _dbSet
            .Where(t => t.Status == status && t.IsActive)
            .Include(t => t.AssignedUser)
            .Include(t => t.CreatedBy)
            .OrderBy(t => t.DueDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<TaskItem>> SearchTasksAsync(string searchTerm)
    {
        return await _dbSet
            .Where(t => t.IsActive && 
                       (t.Title.Contains(searchTerm) || 
                        t.Description.Contains(searchTerm)))
            .Include(t => t.AssignedUser)
            .Include(t => t.CreatedBy)
            .ToListAsync();
    }

    // ... más implementaciones específicas
}
```

### Unit of Work Pattern

```csharp
public interface IUnitOfWork : IDisposable
{
    ITaskRepository Tasks { get; }
    IUserRepository Users { get; }
    ITaskCommentRepository TaskComments { get; }
    ITaskAttachmentRepository TaskAttachments { get; }
    
    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}

public class UnitOfWork : IUnitOfWork
{
    private readonly TaskManagerDbContext _context;
    private IDbContextTransaction? _transaction;

    public UnitOfWork(TaskManagerDbContext context)
    {
        _context = context;
        Tasks = new TaskRepository(_context);
        Users = new UserRepository(_context);
        TaskComments = new TaskCommentRepository(_context);
        TaskAttachments = new TaskAttachmentRepository(_context);
    }

    public ITaskRepository Tasks { get; }
    public IUserRepository Users { get; }
    public ITaskCommentRepository TaskComments { get; }
    public ITaskAttachmentRepository TaskAttachments { get; }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
```

---

## 🎨 Frontend y UI

### Blazor Components Architecture

#### Component Structure

```
Components/
├── Pages/                    # Routable pages
│   ├── Tasks/
│   │   ├── TaskList.razor
│   │   ├── TaskDetails.razor
│   │   ├── CreateTask.razor
│   │   └── EditTask.razor
│   ├── Users/
│   │   ├── UserList.razor
│   │   ├── UserProfile.razor
│   │   └── CreateUser.razor
│   └── Dashboard/
│       ├── Dashboard.razor
│       └── Reports.razor
├── Shared/                   # Reusable components
│   ├── MainLayout.razor
│   ├── NavMenu.razor
│   ├── TaskCard.razor
│   ├── UserCard.razor
│   ├── LoadingSpinner.razor
│   ├── ConfirmDialog.razor
│   └── Pagination.razor
└── Layout/                   # Layout components
    ├── MainLayout.razor
    ├── NavMenu.razor
    └── LoginLayout.razor
```

#### Example Component: TaskCard

```razor
@* TaskCard.razor *@
<div class="card task-card mb-3 @GetPriorityClass()">
    <div class="card-header d-flex justify-content-between align-items-center">
        <h6 class="card-title mb-0">
            <a href="/tasks/@Task.Id" class="text-decoration-none">
                @Task.Title
            </a>
        </h6>
        <span class="badge @GetStatusBadgeClass()">
            @GetStatusText()
        </span>
    </div>
    
    <div class="card-body">
        <p class="card-text">@Task.Description</p>
        
        <div class="row">
            <div class="col-md-6">
                <small class="text-muted">
                    <i class="fas fa-user"></i>
                    @(Task.AssignedUserName ?? "Sin asignar")
                </small>
            </div>
            <div class="col-md-6 text-end">
                <small class="text-muted @GetDueDateClass()">
                    <i class="fas fa-calendar"></i>
                    @GetDueDateText()
                </small>
            </div>
        </div>
    </div>
    
    <div class="card-footer">
        <div class="btn-group" role="group">
            @if (Task.Status == TaskStatus.Pending)
            {
                <button class="btn btn-sm btn-primary" @onclick="() => StartTask()">
                    <i class="fas fa-play"></i> Iniciar
                </button>
            }
            
            @if (Task.Status == TaskStatus.InProgress)
            {
                <button class="btn btn-sm btn-success" @onclick="() => CompleteTask()">
                    <i class="fas fa-check"></i> Completar
                </button>
            }
            
            <button class="btn btn-sm btn-outline-secondary" @onclick="() => EditTask()">
                <i class="fas fa-edit"></i> Editar
            </button>
        </div>
    </div>
</div>

@code {
    [Parameter] public TaskDto Task { get; set; } = new();
    [Parameter] public EventCallback<TaskDto> OnTaskUpdated { get; set; }
    
    private string GetPriorityClass()
    {
        return Task.Priority switch
        {
            TaskPriority.Low => "border-success",
            TaskPriority.Medium => "border-warning",
            TaskPriority.High => "border-danger",
            TaskPriority.Critical => "border-dark",
            _ => ""
        };
    }
    
    private string GetStatusBadgeClass()
    {
        return Task.Status switch
        {
            TaskStatus.Pending => "bg-secondary",
            TaskStatus.InProgress => "bg-primary",
            TaskStatus.Completed => "bg-success",
            TaskStatus.Cancelled => "bg-danger",
            _ => "bg-secondary"
        };
    }
    
    private string GetStatusText()
    {
        return Task.Status switch
        {
            TaskStatus.Pending => "Pendiente",
            TaskStatus.InProgress => "En Progreso",
            TaskStatus.Completed => "Completada",
            TaskStatus.Cancelled => "Cancelada",
            _ => "Desconocido"
        };
    }
    
    private string GetDueDateClass()
    {
        if (Task.DueDate == null) return "";
        
        var daysUntilDue = (Task.DueDate.Value - DateTime.Now).Days;
        return daysUntilDue switch
        {
            < 0 => "text-danger",
            <= 1 => "text-warning",
            _ => ""
        };
    }
    
    private string GetDueDateText()
    {
        if (Task.DueDate == null) return "Sin fecha límite";
        
        var daysUntilDue = (Task.DueDate.Value - DateTime.Now).Days;
        return daysUntilDue switch
        {
            < 0 => $"Vencida hace {Math.Abs(daysUntilDue)} días",
            0 => "Vence hoy",
            1 => "Vence mañana",
            _ => $"Vence en {daysUntilDue} días"
        };
    }
    
    private async Task StartTask()
    {
        // Implementar lógica para iniciar tarea
        await OnTaskUpdated.InvokeAsync(Task);
    }
    
    private async Task CompleteTask()
    {
        // Implementar lógica para completar tarea
        await OnTaskUpdated.InvokeAsync(Task);
    }
    
    private void EditTask()
    {
        // Navegar a página de edición
        // NavigationManager.NavigateTo($"/tasks/edit/{Task.Id}");
    }
}
```

### State Management

#### Service-based State Management

```csharp
public interface IAppStateService
{
    event Action? OnChange;
    
    // User state
    UserDto? CurrentUser { get; }
    bool IsAuthenticated { get; }
    
    // Task state
    List<TaskDto> Tasks { get; }
    TaskDto? SelectedTask { get; }
    
    // UI state
    bool IsLoading { get; }
    string? ErrorMessage { get; }
    
    // Methods
    Task SetCurrentUserAsync(UserDto user);
    Task LoadTasksAsync();
    Task SelectTaskAsync(int taskId);
    void SetLoading(bool isLoading);
    void SetError(string? error);
    void ClearError();
}

public class AppStateService : IAppStateService
{
    private readonly ITaskService _taskService;
    private readonly ILogger<AppStateService> _logger;

    public AppStateService(ITaskService taskService, ILogger<AppStateService> logger)
    {
        _taskService = taskService;
        _logger = logger;
    }

    public event Action? OnChange;

    // State properties
    public UserDto? CurrentUser { get; private set; }
    public bool IsAuthenticated => CurrentUser != null;
    public List<TaskDto> Tasks { get; private set; } = new();
    public TaskDto? SelectedTask { get; private set; }
    public bool IsLoading { get; private set; }
    public string? ErrorMessage { get; private set; }

    public async Task SetCurrentUserAsync(UserDto user)
    {
        CurrentUser = user;
        NotifyStateChanged();
        
        // Load user's tasks
        await LoadTasksAsync();
    }

    public async Task LoadTasksAsync()
    {
        try
        {
            SetLoading(true);
            ClearError();
            
            var tasks = await _taskService.GetAllTasksAsync();
            Tasks = tasks.ToList();
            
            NotifyStateChanged();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading tasks");
            SetError("Error al cargar las tareas");
        }
        finally
        {
            SetLoading(false);
        }
    }

    public async Task SelectTaskAsync(int taskId)
    {
        try
        {
            SelectedTask = await _taskService.GetTaskByIdAsync(taskId);
            NotifyStateChanged();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error selecting task {TaskId}", taskId);
            SetError("Error al cargar la tarea");
        }
    }

    public void SetLoading(bool isLoading)
    {
        IsLoading = isLoading;
        NotifyStateChanged();
    }

    public void SetError(string? error)
    {
        ErrorMessage = error;
        NotifyStateChanged();
    }

    public void ClearError()
    {
        ErrorMessage = null;
        NotifyStateChanged();
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}
```

### JavaScript Interop

#### Chart.js Integration

```csharp
public class ChartJsInterop
{
    private readonly IJSRuntime _jsRuntime;

    public ChartJsInterop(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public async Task<bool> CreateChart(string canvasId, object config)
    {
        try
        {
            await _jsRuntime.InvokeVoidAsync("chartJsInterop.createChart", canvasId, config);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public async Task UpdateChart(string canvasId, object data)
    {
        await _jsRuntime.InvokeVoidAsync("chartJsInterop.updateChart", canvasId, data);
    }

    public async Task DestroyChart(string canvasId)
    {
        await _jsRuntime.InvokeVoidAsync("chartJsInterop.destroyChart", canvasId);
    }
}
```

#### JavaScript Functions

```javascript
// wwwroot/js/chartjs-interop.js
window.chartJsInterop = {
    charts: {},
    
    createChart: function (canvasId, config) {
        const canvas = document.getElementById(canvasId);
        if (!canvas) {
            console.error('Canvas not found:', canvasId);
            return;
        }
        
        // Destroy existing chart if exists
        if (this.charts[canvasId]) {
            this.charts[canvasId].destroy();
        }
        
        // Create new chart
        this.charts[canvasId] = new Chart(canvas, config);
    },
    
    updateChart: function (canvasId, data) {
        const chart = this.charts[canvasId];
        if (chart) {
            chart.data = data;
            chart.update();
        }
    },
    
    destroyChart: function (canvasId) {
        const chart = this.charts[canvasId];
        if (chart) {
            chart.destroy();
            delete this.charts[canvasId];
        }
    }
};
```

---

## 🔒 Seguridad

### Autenticación JWT

#### JWT Configuration

```csharp
public class JwtSettings
{
    public string SecretKey { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int ExpirationMinutes { get; set; } = 60;
}

public class JwtService
{
    private readonly JwtSettings _jwtSettings;
    private readonly ILogger<JwtService> _logger;

    public JwtService(IOptions<JwtSettings> jwtSettings, ILogger<JwtService> logger)
    {
        _jwtSettings = jwtSettings.Value;
        _logger = logger;
    }

    public string GenerateToken(UserDto user)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_jwtSettings.SecretKey);
        
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.Email, user.Email),
            new("FullName", user.FullName),
            new("Department", user.Departamento)
        };

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes),
            Issuer = _jwtSettings.Issuer,
            Audience = _jwtSettings.Audience,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key), 
                SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    public ClaimsPrincipal? ValidateToken(string token)
    {
        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_jwtSettings.SecretKey);

            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidIssuer = _jwtSettings.Issuer,
                ValidateAudience = true,
                ValidAudience = _jwtSettings.Audience,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };

            var principal = tokenHandler.ValidateToken(token, validationParameters, out _);
            return principal;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Token validation failed");
            return null;
        }
    }
}
```

### Authorization

#### Custom Authorization Policies

```csharp
public static class AuthorizationPolicies
{
    public const string RequireAdminRole = "RequireAdminRole";
    public const string RequireUserRole = "RequireUserRole";
    public const string RequireTaskOwnership = "RequireTaskOwnership";
}

// Startup configuration
services.AddAuthorization(options =>
{
    options.AddPolicy(AuthorizationPolicies.RequireAdminRole, policy =>
        policy.RequireClaim("Role", "Admin"));
        
    options.AddPolicy(AuthorizationPolicies.RequireUserRole, policy =>
        policy.RequireClaim("Role", "User", "Admin"));
        
    options.AddPolicy(AuthorizationPolicies.RequireTaskOwnership, policy =>
        policy.Requirements.Add(new TaskOwnershipRequirement()));
});

// Custom requirement
public class TaskOwnershipRequirement : IAuthorizationRequirement { }

public class TaskOwnershipHandler : AuthorizationHandler<TaskOwnershipRequirement>
{
    private readonly ITaskService _taskService;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public TaskOwnershipHandler(ITaskService taskService, IHttpContextAccessor httpContextAccessor)
    {
        _taskService = taskService;
        _httpContextAccessor = httpContextAccessor;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        TaskOwnershipRequirement requirement)
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null) return;

        // Get task ID from route
        if (!httpContext.Request.RouteValues.TryGetValue("id", out var taskIdValue) ||
            !int.TryParse(taskIdValue?.ToString(), out var taskId))
        {
            return;
        }

        // Get current user ID
        var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
        {
            return;
        }

        // Check if user owns the task or is admin
        var task = await _taskService.GetTaskByIdAsync(taskId);
        if (task != null && (task.AssignedUserId == userId || task.CreatedById == userId))
        {
            context.Succeed(requirement);
        }
        else if (context.User.HasClaim("Role", "Admin"))
        {
            context.Succeed(requirement);
        }
    }
}
```

### Input Validation

#### FluentValidation

```csharp
public class CreateTaskDtoValidator : AbstractValidator<CreateTaskDto>
{
    public CreateTaskDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("El título es requerido")
            .MaximumLength(200).WithMessage("El título no puede exceder 200 caracteres")
            .Must(BeValidTitle).WithMessage("El título contiene caracteres no válidos");

        RuleFor(x => x.Description)
            .MaximumLength(2000).WithMessage("La descripción no puede exceder 2000 caracteres");

        RuleFor(x => x.Priority)
            .IsInEnum().WithMessage("La prioridad debe ser un valor válido");

        RuleFor(x => x.DueDate)
            .GreaterThan(DateTime.Now).WithMessage("La fecha límite debe ser futura")
            .When(x => x.DueDate.HasValue);

        RuleFor(x => x.AssignedUserId)
            .GreaterThan(0).WithMessage("El ID del usuario asignado debe ser válido")
            .When(x => x.AssignedUserId.HasValue);
    }

    private bool BeValidTitle(string title)
    {
        // Custom validation logic
        return !string.IsNullOrWhiteSpace(title) && 
               !title.Contains("<script>", StringComparison.OrdinalIgnoreCase);
    }
}
```

### Data Protection

#### Sensitive Data Encryption

```csharp
public class DataProtectionService
{
    private readonly IDataProtector _protector;

    public DataProtectionService(IDataProtectionProvider provider)
    {
        _protector = provider.CreateProtector("TaskManager.SensitiveData");
    }

    public string Protect(string plainText)
    {
        return _protector.Protect(plainText);
    }

    public string Unprotect(string cipherText)
    {
        return _protector.Unprotect(cipherText);
    }
}

// Usage in service
public class UserService : IUserService
{
    private readonly DataProtectionService _dataProtection;

    public async Task<UserDto> CreateUserAsync(CreateUserDto createUserDto)
    {
        var user = new User
        {
            FullName = createUserDto.FullName,
            Email = createUserDto.Email,
            Username = createUserDto.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(createUserDto.Password),
            // Encrypt sensitive data
            PersonalData = _dataProtection.Protect(createUserDto.PersonalData)
        };

        // ... rest of implementation
    }
}
```

---

## 🧪 Testing

### Unit Testing Strategy

#### Test Structure

```
tests/
├── TaskManager.UnitTests/
│   ├── Services/
│   │   ├── TaskServiceTests.cs
│   │   ├── UserServiceTests.cs
│   │   └── NotificationServiceTests.cs
│   ├── Controllers/
│   │   ├── TasksControllerTests.cs
│   │   └── UsersControllerTests.cs
│   ├── Domain/
│   │   ├── TaskItemTests.cs
│   │   └── UserTests.cs
│   ├── Validators/
│   │   ├── CreateTaskDtoValidatorTests.cs
│   │   └── UpdateUserDtoValidatorTests.cs
│   └── Helpers/
│       ├── TestDataBuilder.cs
│       └── MockHelper.cs
├── TaskManager.IntegrationTests/
│   ├── Controllers/
│   ├── Database/
│   └── Services/
└── TaskManager.E2ETests/
    ├── Pages/
    └── Scenarios/
```

#### Example Unit Test

```csharp
public class TaskServiceTests
{
    private readonly Mock<IUnitOfWork> _mockUnitOfWork;
    private readonly Mock<IMapper> _mockMapper;
    private readonly Mock<ILogger<TaskService>> _mockLogger;
    private readonly TaskService _taskService;

    public TaskServiceTests()
    {
        _mockUnitOfWork = new Mock<IUnitOfWork>();
        _mockMapper = new Mock<IMapper>();
        _mockLogger = new Mock<ILogger<TaskService>>();
        _taskService = new TaskService(_mockUnitOfWork.Object, _mockMapper.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task GetAllTasksAsync_ShouldReturnAllTasks_WhenTasksExist()
    {
        // Arrange
        var tasks = TestDataBuilder.CreateTaskItems(3);
        var taskDtos = TestDataBuilder.CreateTaskDtos(3);

        _mockUnitOfWork.Setup(x => x.Tasks.GetAllAsync())
            .ReturnsAsync(tasks);
        _mockMapper.Setup(x => x.Map<IEnumerable<TaskDto>>(tasks))
            .Returns(taskDtos);

        // Act
        var result = await _taskService.GetAllTasksAsync();

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(3);
        result.Should().BeEquivalentTo(taskDtos);
        
        _mockUnitOfWork.Verify(x => x.Tasks.GetAllAsync(), Times.Once);
        _mockMapper.Verify(x => x.Map<IEnumerable<TaskDto>>(tasks), Times.Once);
    }

    [Fact]
    public async Task CreateTaskAsync_ShouldCreateTask_WhenValidDataProvided()
    {
        // Arrange
        var createTaskDto = TestDataBuilder.CreateValidCreateTaskDto();
        var taskItem = TestDataBuilder.CreateTaskItem();
        var taskDto = TestDataBuilder.CreateTaskDto();

        _mockMapper.Setup(x => x.Map<TaskItem>(createTaskDto))
            .Returns(taskItem);
        _mockUnitOfWork.Setup(x => x.Tasks.AddAsync(It.IsAny<TaskItem>()))
            .ReturnsAsync(taskItem);
        _mockUnitOfWork.Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);
        _mockMapper.Setup(x => x.Map<TaskDto>(taskItem))
            .Returns(taskDto);

        // Act
        var result = await _taskService.CreateTaskAsync(createTaskDto);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(taskDto);
        
        _mockUnitOfWork.Verify(x => x.Tasks.AddAsync(It.IsAny<TaskItem>()), Times.Once);
        _mockUnitOfWork.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task GetTaskByIdAsync_ShouldReturnNull_WhenTaskNotFound()
    {
        // Arrange
        var taskId = 999;
        _mockUnitOfWork.Setup(x => x.Tasks.GetByIdAsync(taskId))
            .ReturnsAsync((TaskItem?)null);

        // Act
        var result = await _taskService.GetTaskByIdAsync(taskId);

        // Assert
        result.Should().BeNull();
        _mockUnitOfWork.Verify(x => x.Tasks.GetByIdAsync(taskId), Times.Once);
    }

    [Theory]
    [InlineData(TaskStatus.Pending)]
    [InlineData(TaskStatus.InProgress)]
    [InlineData(TaskStatus.Completed)]
    public async Task GetTasksByStatusAsync_ShouldReturnTasksWithSpecificStatus(TaskStatus status)
    {
        // Arrange
        var tasks = TestDataBuilder.CreateTaskItemsWithStatus(status, 2);
        var taskDtos = TestDataBuilder.CreateTaskDtosWithStatus(status, 2);

        _mockUnitOfWork.Setup(x => x.Tasks.GetTasksByStatusAsync(status))
            .ReturnsAsync(tasks);
        _mockMapper.Setup(x => x.Map<IEnumerable<TaskDto>>(tasks))
            .Returns(taskDtos);

        // Act
        var result = await _taskService.GetTasksByStatusAsync(status);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result.Should().OnlyContain(t => t.Status == status);
    }
}
```

#### Test Data Builder

```csharp
public static class TestDataBuilder
{
    public static TaskItem CreateTaskItem(int id = 1)
    {
        return new TaskItem
        {
            Id = id,
            Title = $"Test Task {id}",
            Description = $"Description for task {id}",
            Status = TaskStatus.Pending,
            Priority = TaskPriority.Medium,
            DueDate = DateTime.Now.AddDays(7),
            AssignedUserId = 1,
            CreatedById = 1,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now,
            IsActive = true
        };
    }

    public static List<TaskItem> CreateTaskItems(int count)
    {
        return Enumerable.Range(1, count)
            .Select(CreateTaskItem)
            .ToList();
    }

    public static TaskDto CreateTaskDto(int id = 1)
    {
        return new TaskDto
        {
            Id = id,
            Title = $"Test Task {id}",
            Description = $"Description for task {id}",
            Status = TaskStatus.Pending,
            Priority = TaskPriority.Medium,
            DueDate = DateTime.Now.AddDays(7),
            AssignedUserId = 1,
            AssignedUserName = "Test User",
            CreatedById = 1,
            CreatedByName = "Test Creator",
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };
    }

    public static CreateTaskDto CreateValidCreateTaskDto()
    {
        return new CreateTaskDto
        {
            Title = "New Test Task",
            Description = "Description for new task",
            Priority = TaskPriority.Medium,
            DueDate = DateTime.Now.AddDays(7),
            AssignedUserId = 1
        };
    }

    public static User CreateUser(int id = 1)
    {
        return new User
        {
            Id = id,
            FullName = $"Test User {id}",
            Email = $"user{id}@test.com",
            Username = $"user{id}",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
            Departamento = "Test Department",
            IsActive = true,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };
    }
}
```

### Integration Testing

#### Test Setup

```csharp
public class TasksControllerIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public TasksControllerIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = _factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                // Remove the app DbContext registration
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<TaskManagerDbContext>));
                if (descriptor != null)
                    services.Remove(descriptor);

                // Add DbContext using in-memory database for testing
                services.AddDbContext<TaskManagerDbContext>(options =>
                {
                    options.UseInMemoryDatabase("InMemoryDbForTesting");
                });
            });
        }).CreateClient();
    }

    [Fact]
    public async Task GetTasks_ShouldReturnOkResult_WhenAuthenticated()
    {
        // Arrange
        await SeedTestData();
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.GetAsync("/api/tasks");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var content = await response.Content.ReadAsStringAsync();
        var tasks = JsonSerializer.Deserialize<List<TaskDto>>(content);
        tasks.Should().NotBeNull();
        tasks.Should().HaveCountGreaterThan(0);
    }

    private async Task SeedTestData()
    {
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TaskManagerDbContext>();
        
        if (!context.Users.Any())
        {
            var user = TestDataBuilder.CreateUser();
            context.Users.Add(user);
            
            var tasks = TestDataBuilder.CreateTaskItems(3);
            context.TaskItems.AddRange(tasks);
            
            await context.SaveChangesAsync();
        }
    }

    private async Task<string> GetAuthTokenAsync()
    {
        var loginRequest = new
        {
            Username = "user1",
            Password = "password123"
        };

        var response = await _client.PostAsJsonAsync("/api/auth/login", loginRequest);
        var content = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<LoginResponse>(content);
        
        return result?.Token ?? string.Empty;
    }
}
```

### End-to-End Testing

#### Playwright Configuration

```csharp
[TestClass]
public class TaskManagementE2ETests
{
    private IPlaywright _playwright = null!;
    private IBrowser _browser = null!;
    private IPage _page = null!;

    [TestInitialize]
    public async Task Setup()
    {
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = false,
            SlowMo = 1000
        });
        _page = await _browser.NewPageAsync();
    }

    [TestMethod]
    public async Task CreateTask_ShouldCreateNewTask_WhenValidDataProvided()
    {
        // Navigate to login page
        await _page.GotoAsync("https://localhost:7000/login");
        
        // Login
        await _page.FillAsync("#username", "admin");
        await _page.FillAsync("#password", "admin123");
        await _page.ClickAsync("#login-button");
        
        // Wait for dashboard
        await _page.WaitForURLAsync("**/dashboard");
        
        // Navigate to create task
        await _page.ClickAsync("text=Nueva Tarea");
        await _page.WaitForURLAsync("**/tasks/create");
        
        // Fill task form
        await _page.FillAsync("#task-title", "E2E Test Task");
        await _page.FillAsync("#task-description", "Task created by E2E test");
        await _page.SelectOptionAsync("#task-priority", "High");
        await _page.FillAsync("#task-due-date", "2024-12-31");
        
        // Submit form
        await _page.ClickAsync("#create-task-button");
        
        // Verify success
        await _page.WaitForSelectorAsync(".alert-success");
        var successMessage = await _page.TextContentAsync(".alert-success");
        Assert.IsTrue(successMessage?.Contains("Tarea creada exitosamente"));
        
        // Verify task appears in list
        await _page.GotoAsync("https://localhost:7000/tasks");
        var taskTitle = await _page.TextContentAsync("text=E2E Test Task");
        Assert.IsNotNull(taskTitle);
    }

    [TestCleanup]
    public async Task Cleanup()
    {
        await _browser.CloseAsync();
        _playwright.Dispose();
    }
}
```

---

## 🚀 Despliegue

### Docker Configuration

#### Dockerfile

```dockerfile
# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj files and restore dependencies
COPY ["src/TaskManager.Web/TaskManager.Web.csproj", "src/TaskManager.Web/"]
COPY ["src/TaskManager.Application/TaskManager.Application.csproj", "src/TaskManager.Application/"]
COPY ["src/TaskManager.Domain/TaskManager.Domain.csproj", "src/TaskManager.Domain/"]
COPY ["src/TaskManager.Infrastructure/TaskManager.Infrastructure.csproj", "src/TaskManager.Infrastructure/"]

RUN dotnet restore "src/TaskManager.Web/TaskManager.Web.csproj"

# Copy source code and build
COPY . .
WORKDIR "/src/src/TaskManager.Web"
RUN dotnet build "TaskManager.Web.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "TaskManager.Web.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Install SQLite (if using SQLite)
RUN apt-get update && apt-get install -y sqlite3 && rm -rf /var/lib/apt/lists/*

# Copy published app
COPY --from=publish /app/publish .

# Create directory for database
RUN mkdir -p /app/data

# Set environment variables
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:80
ENV ConnectionStrings__DefaultConnection="Data Source=/app/data/taskmanager.db"

# Expose port
EXPOSE 80

ENTRYPOINT ["dotnet", "TaskManager.Web.dll"]
```

#### Docker Compose

```yaml
# docker-compose.yml
version: '3.8'

services:
  taskmanager-web:
    build:
      context: .
      dockerfile: Dockerfile
    ports:
      - "8080:80"
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ConnectionStrings__DefaultConnection=Data Source=/app/data/taskmanager.db
      - JwtSettings__SecretKey=${JWT_SECRET_KEY}
      - EmailSettings__SmtpServer=${SMTP_SERVER}
      - EmailSettings__SmtpPort=${SMTP_PORT}
      - EmailSettings__Username=${SMTP_USERNAME}
      - EmailSettings__Password=${SMTP_PASSWORD}
    volumes:
      - taskmanager-data:/app/data
    restart: unless-stopped
    healthcheck:
      test: ["CMD", "curl", "-f", "http://localhost/health"]
      interval: 30s
      timeout: 10s
      retries: 3

  # Optional: SQL Server for production
  taskmanager-db:
    image: mcr.microsoft.com/mssql/server:2022-latest
    environment:
      - ACCEPT_EULA=Y
      - SA_PASSWORD=${SQL_SERVER_PASSWORD}
      - MSSQL_PID=Express
    ports:
      - "1433:1433"
    volumes:
      - sqlserver-data:/var/opt/mssql
    restart: unless-stopped

  # Optional: Redis for caching
  taskmanager-redis:
    image: redis:7-alpine
    ports:
      - "6379:6379"
    volumes:
      - redis-data:/data
    restart: unless-stopped
    command: redis-server --appendonly yes

volumes:
  taskmanager-data:
  sqlserver-data:
  redis-data:
```

#### Environment Variables

```bash
# .env file for docker-compose
JWT_SECRET_KEY=your-super-secret-jwt-key-for-production
SQL_SERVER_PASSWORD=YourStrong!Passw0rd
SMTP_SERVER=smtp.gmail.com
SMTP_PORT=587
SMTP_USERNAME=your-email@gmail.com
SMTP_PASSWORD=your-app-password
```

### Azure Deployment

#### Azure App Service Configuration

```yaml
# azure-pipelines.yml
trigger:
- main

pool:
  vmImage: 'ubuntu-latest'

variables:
  buildConfiguration: 'Release'
  dotNetFramework: 'net8.0'
  dotNetVersion: '8.0.x'
  targetRuntime: 'linux-x64'

stages:
- stage: Build
  displayName: Build stage
  jobs:
  - job: Build
    displayName: Build
    steps:
    - task: UseDotNet@2
      displayName: 'Use .NET Core SDK $(dotNetVersion)'
      inputs:
        version: $(dotNetVersion)

    - task: DotNetCoreCLI@2
      displayName: 'Restore project dependencies'
      inputs:
        command: 'restore'
        projects: '**/*.csproj'

    - task: DotNetCoreCLI@2
      displayName: 'Build the project - $(buildConfiguration)'
      inputs:
        command: 'build'
        arguments: '--no-restore --configuration $(buildConfiguration)'
        projects: '**/*.csproj'

    - task: DotNetCoreCLI@2
      displayName: 'Run unit tests'
      inputs:
        command: 'test'
        projects: 'tests/**/*UnitTests.csproj'
        arguments: '--no-build --configuration $(buildConfiguration) --collect:"XPlat Code Coverage" -- DataCollectionRunSettings.DataCollectors.DataCollector.Configuration.Format=opencover'

    - task: DotNetCoreCLI@2
      displayName: 'Publish the project - $(buildConfiguration)'
      inputs:
        command: 'publish'
        projects: 'src/TaskManager.Web/TaskManager.Web.csproj'
        publishWebProjects: false
        arguments: '--no-build --configuration $(buildConfiguration) --output $(Build.ArtifactStagingDirectory)/$(buildConfiguration)'
        zipAfterPublish: true

    - publish: $(Build.ArtifactStagingDirectory)
      artifact: drop

- stage: Deploy
  displayName: Deploy stage
  dependsOn: Build
  condition: succeeded()
  jobs:
  - deployment: Deploy
    displayName: Deploy
    environment: 'production'
    strategy:
      runOnce:
        deploy:
          steps:
          - task: AzureWebApp@1
            displayName: 'Azure Web App Deploy'
            inputs:
              azureSubscription: '$(azureServiceConnection)'
              appType: 'webAppLinux'
              appName: '$(webAppName)'
              package: '$(Pipeline.Workspace)/drop/$(buildConfiguration)/*.zip'
```

### Health Checks

#### Health Check Configuration

```csharp
// Program.cs
builder.Services.AddHealthChecks()
    .AddDbContextCheck<TaskManagerDbContext>()
    .AddCheck<EmailHealthCheck>("email")
    .AddCheck<ExternalApiHealthCheck>("external-api");

app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});

app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready"),
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});

app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = _ => false,
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});
```

#### Custom Health Checks

```csharp
public class EmailHealthCheck : IHealthCheck
{
    private readonly IEmailService _emailService;

    public EmailHealthCheck(IEmailService emailService)
    {
        _emailService = emailService;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context, 
        CancellationToken cancellationToken = default)
    {
        try
        {
            var isHealthy = await _emailService.TestConnectionAsync();
            
            if (isHealthy)
            {
                return HealthCheckResult.Healthy("Email service is working correctly.");
            }
            
            return HealthCheckResult.Unhealthy("Email service is not responding.");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("Email service check failed.", ex);
        }
    }
}
```

---

## 📊 Monitoreo y Logging

### Structured Logging with Serilog

#### Serilog Configuration

```csharp
// Program.cs
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Information)
    .Enrich.FromLogContext()
    .Enrich.WithProperty("Application", "TaskManager")
    .Enrich.WithProperty("Environment", builder.Environment.EnvironmentName)
    .WriteTo.Console(outputTemplate: 
        "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}")
    .WriteTo.File("logs/taskmanager-.log", 
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 30,
        outputTemplate: 
            "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}")
    .WriteTo.Seq("http://localhost:5341") // Optional: Seq for log aggregation
    .CreateLogger();

builder.Host.UseSerilog();
```

#### Logging Best Practices

```csharp
public class TaskService : ITaskService
{
    private readonly ILogger<TaskService> _logger;

    public async Task<TaskDto> CreateTaskAsync(CreateTaskDto createTaskDto)
    {
        using var scope = _logger.BeginScope("Creating task {TaskTitle}", createTaskDto.Title);
        
        try
        {
            _logger.LogInformation("Starting task creation for user {UserId}", createTaskDto.CreatedById);
            
            var taskItem = _mapper.Map<TaskItem>(createTaskDto);
            await _unitOfWork.Tasks.AddAsync(taskItem);
            await _unitOfWork.SaveChangesAsync();
            
            var result = _mapper.Map<TaskDto>(taskItem);
            
            _logger.LogInformation("Task created successfully with ID {TaskId}", result.Id);
            
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create task {TaskTitle} for user {UserId}", 
                createTaskDto.Title, createTaskDto.CreatedById);
            throw;
        }
    }
}
```

### Application Insights Integration

#### Configuration

```csharp
// Program.cs
builder.Services.AddApplicationInsightsTelemetry(options =>
{
    options.ConnectionString = builder.Configuration.GetConnectionString("ApplicationInsights");
});

// Custom telemetry
builder.Services.AddSingleton<ITelemetryInitializer, CustomTelemetryInitializer>();
```

#### Custom Telemetry

```csharp
public class CustomTelemetryInitializer : ITelemetryInitializer
{
    public void Initialize(ITelemetry telemetry)
    {
        telemetry.Context.GlobalProperties["Application"] = "TaskManager";
        telemetry.Context.GlobalProperties["Version"] = Assembly.GetExecutingAssembly()
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? "Unknown";
    }
}

public class TaskService : ITaskService
{
    private readonly TelemetryClient _telemetryClient;

    public async Task<TaskDto> CompleteTaskAsync(int id)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            var result = await InternalCompleteTaskAsync(id);
            
            // Track custom metric
            _telemetryClient.TrackMetric("TaskCompletion.Duration", stopwatch.ElapsedMilliseconds);
            _telemetryClient.TrackEvent("TaskCompleted", new Dictionary<string, string>
            {
                ["TaskId"] = id.ToString(),
                ["Duration"] = stopwatch.ElapsedMilliseconds.ToString()
            });
            
            return result;
        }
        catch (Exception ex)
        {
            _telemetryClient.TrackException(ex, new Dictionary<string, string>
            {
                ["TaskId"] = id.ToString(),
                ["Operation"] = "CompleteTask"
            });
            throw;
        }
    }
}
```

### Performance Monitoring

#### Custom Middleware

```csharp
public class PerformanceMonitoringMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<PerformanceMonitoringMiddleware> _logger;
    private readonly TelemetryClient _telemetryClient;

    public PerformanceMonitoringMiddleware(
        RequestDelegate next, 
        ILogger<PerformanceMonitoringMiddleware> logger,
        TelemetryClient telemetryClient)
    {
        _next = next;
        _logger = logger;
        _telemetryClient = telemetryClient;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var requestPath = context.Request.Path.Value;
        
        try
        {
            await _next(context);
        }
        finally
        {
            stopwatch.Stop();
            var elapsed = stopwatch.ElapsedMilliseconds;
            
            if (elapsed > 1000) // Log slow requests
            {
                _logger.LogWarning("Slow request detected: {RequestPath} took {ElapsedMs}ms", 
                    requestPath, elapsed);
            }
            
            _telemetryClient.TrackMetric("Request.Duration", elapsed, new Dictionary<string, string>
            {
                ["Path"] = requestPath ?? "Unknown",
                ["Method"] = context.Request.Method,
                ["StatusCode"] = context.Response.StatusCode.ToString()
            });
        }
    }
}
```

---

## 🤝 Contribución

### Coding Standards

#### C# Coding Guidelines

```csharp
// ✅ Good: Clear naming and single responsibility
public class TaskService : ITaskService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<TaskService> _logger;

    public async Task<TaskDto> CreateTaskAsync(CreateTaskDto createTaskDto)
    {
        // Implementation
    }
}

// ❌ Bad: Poor naming and multiple responsibilities
public class TaskManager
{
    public void DoStuff(object data)
    {
        // Implementation
    }
}
```

#### File Organization

```
src/
├── TaskManager.Domain/
│   ├── Entities/           # One entity per file
│   ├── Enums/             # Related enums can be grouped
│   ├── ValueObjects/      # One value object per file
│   └── Interfaces/        # One interface per file
├── TaskManager.Application/
│   ├── DTOs/              # Group related DTOs
│   ├── Commands/          # One command per file
│   ├── Queries/           # One query per file
│   └── Validators/        # One validator per file
```

### Git Workflow

#### Branch Naming Convention

```bash
# Feature branches
feature/task-management
feature/user-authentication
feature/email-notifications

# Bug fix branches
bugfix/task-creation-validation
bugfix/user-login-issue

# Hotfix branches
hotfix/security-vulnerability
hotfix/critical-bug-fix

# Release branches
release/v1.0.0
release/v1.1.0
```

#### Commit Message Format

```bash
# Format: <type>(<scope>): <description>

# Examples:
feat(tasks): add task creation functionality
fix(auth): resolve JWT token validation issue
docs(api): update API documentation
test(services): add unit tests for TaskService
refactor(data): improve repository pattern implementation
style(ui): update button styling
perf(db): optimize task query performance
chore(deps): update NuGet packages
```

### Pull Request Template

```markdown
## Description
Brief description of the changes made.

## Type of Change
- [ ] Bug fix (non-breaking change which fixes an issue)
- [ ] New feature (non-breaking change which adds functionality)
- [ ] Breaking change (fix or feature that would cause existing functionality to not work as expected)
- [ ] Documentation update

## Testing
- [ ] Unit tests added/updated
- [ ] Integration tests added/updated
- [ ] Manual testing completed
- [ ] All tests pass

## Checklist
- [ ] Code follows the project's coding standards
- [ ] Self-review of code completed
- [ ] Code is properly commented
- [ ] Documentation updated (if applicable)
- [ ] No new warnings introduced
- [ ] Performance impact considered

## Screenshots (if applicable)
Add screenshots to help explain your changes.

## Additional Notes
Any additional information or context about the changes.
```

### Development Setup

#### Prerequisites Checklist

- [ ] .NET 8.0 SDK installed
- [ ] Visual Studio 2022 or VS Code with C# extension
- [ ] Git configured with user name and email
- [ ] SQL Server or SQLite available
- [ ] Node.js (for frontend tooling, if needed)

#### First-time Setup

```bash
# 1. Clone repository
git clone https://github.com/company/taskmanager-system.git
cd taskmanager-system

# 2. Install dependencies
dotnet restore

# 3. Set up database
dotnet ef database update --project src/TaskManager.Infrastructure

# 4. Run tests
dotnet test

# 5. Start application
dotnet run --project src/TaskManager.Web
```

---

## 📚 Recursos Adicionales

### Documentación Relacionada

- [API Documentation](./API_Documentation.md)
- [User Guide](./User_Guide.md)
- [Database Scripts](../scripts/database/README.md)

### Enlaces Útiles

- [.NET 8 Documentation](https://docs.microsoft.com/en-us/dotnet/)
- [Blazor Documentation](https://docs.microsoft.com/en-us/aspnet/core/blazor/)
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)
- [xUnit Testing](https://xunit.net/)
- [Serilog Documentation](https://serilog.net/)

### Contacto y Soporte

- **Equipo de Desarrollo**: dev-team@company.com
- **Soporte Técnico**: support@company.com
- **Documentación**: docs@company.com

---

*Última actualización: Diciembre 2024*
*Versión del documento: 1.0*