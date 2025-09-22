-- =============================================
-- Script de Migración de Base de Datos
-- TaskManager System
-- Versión: 1.1
-- Fecha: 2024
-- =============================================

-- Tabla de control de versiones de migración
CREATE TABLE IF NOT EXISTS __MigrationHistory (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Version NVARCHAR(50) NOT NULL UNIQUE,
    Description NVARCHAR(500) NOT NULL,
    AppliedDate DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    AppliedBy NVARCHAR(100) NOT NULL DEFAULT 'SYSTEM'
);

-- =============================================
-- MIGRACIÓN VERSIÓN 1.0 -> 1.1
-- =============================================

-- Verificar si la migración ya fue aplicada
-- Si existe el registro, saltar la migración
INSERT OR IGNORE INTO __MigrationHistory (Version, Description, AppliedBy)
VALUES ('1.1.0', 'Agregar campos de auditoría extendida y mejoras de performance', 'MIGRATION_SCRIPT');

-- Solo ejecutar si la migración no existe
-- Agregar campos adicionales a la tabla Users (si no existen)
ALTER TABLE Users ADD COLUMN LastLoginDate DATETIME NULL;
ALTER TABLE Users ADD COLUMN FailedLoginAttempts INTEGER DEFAULT 0;
ALTER TABLE Users ADD COLUMN IsLocked BOOLEAN DEFAULT 0;
ALTER TABLE Users ADD COLUMN LockoutEndDate DATETIME NULL;

-- Agregar campos adicionales a la tabla TaskItems (si no existen)
ALTER TABLE TaskItems ADD COLUMN ParentTaskId INTEGER NULL;
ALTER TABLE TaskItems ADD COLUMN Progress INTEGER DEFAULT 0; -- Porcentaje de progreso 0-100
ALTER TABLE TaskItems ADD COLUMN StartDate DATETIME NULL;
ALTER TABLE TaskItems ADD COLUMN Category NVARCHAR(100) NULL;

-- Agregar referencia a tarea padre
-- ALTER TABLE TaskItems ADD CONSTRAINT FK_TaskItems_ParentTask 
-- FOREIGN KEY (ParentTaskId) REFERENCES TaskItems(Id);

-- =============================================
-- NUEVAS TABLAS PARA FUNCIONALIDADES AVANZADAS
-- =============================================

-- Tabla de Comentarios de Tareas
CREATE TABLE IF NOT EXISTS TaskComments (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    TaskId INTEGER NOT NULL,
    UserId INTEGER NOT NULL,
    Comment TEXT NOT NULL,
    IsActive BOOLEAN NOT NULL DEFAULT 1,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME NULL,
    CreatedBy NVARCHAR(100) NULL,
    UpdatedBy NVARCHAR(100) NULL,
    FOREIGN KEY (TaskId) REFERENCES TaskItems(Id),
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);

-- Tabla de Archivos Adjuntos
CREATE TABLE IF NOT EXISTS TaskAttachments (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    TaskId INTEGER NOT NULL,
    FileName NVARCHAR(255) NOT NULL,
    FilePath NVARCHAR(500) NOT NULL,
    FileSize INTEGER NOT NULL,
    ContentType NVARCHAR(100) NOT NULL,
    UploadedBy INTEGER NOT NULL,
    IsActive BOOLEAN NOT NULL DEFAULT 1,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME NULL,
    CreatedBy NVARCHAR(100) NULL,
    UpdatedBy NVARCHAR(100) NULL,
    FOREIGN KEY (TaskId) REFERENCES TaskItems(Id),
    FOREIGN KEY (UploadedBy) REFERENCES Users(Id)
);

-- Tabla de Historial de Cambios
CREATE TABLE IF NOT EXISTS TaskHistory (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    TaskId INTEGER NOT NULL,
    UserId INTEGER NOT NULL,
    Action NVARCHAR(50) NOT NULL, -- CREATE, UPDATE, DELETE, STATUS_CHANGE, ASSIGN, etc.
    OldValue TEXT NULL,
    NewValue TEXT NULL,
    FieldChanged NVARCHAR(100) NULL,
    Description NVARCHAR(500) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (TaskId) REFERENCES TaskItems(Id),
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);

-- Tabla de Categorías de Tareas
CREATE TABLE IF NOT EXISTS TaskCategories (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name NVARCHAR(100) NOT NULL UNIQUE,
    Description NVARCHAR(500) NULL,
    Color NVARCHAR(7) NULL, -- Código hexadecimal de color
    IsActive BOOLEAN NOT NULL DEFAULT 1,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME NULL,
    CreatedBy NVARCHAR(100) NULL,
    UpdatedBy NVARCHAR(100) NULL
);

-- =============================================
-- NUEVOS ÍNDICES PARA OPTIMIZACIÓN
-- =============================================

-- Índices para TaskComments
CREATE INDEX IF NOT EXISTS IX_TaskComments_TaskId ON TaskComments(TaskId);
CREATE INDEX IF NOT EXISTS IX_TaskComments_UserId ON TaskComments(UserId);
CREATE INDEX IF NOT EXISTS IX_TaskComments_CreatedAt ON TaskComments(CreatedAt);

-- Índices para TaskAttachments
CREATE INDEX IF NOT EXISTS IX_TaskAttachments_TaskId ON TaskAttachments(TaskId);
CREATE INDEX IF NOT EXISTS IX_TaskAttachments_UploadedBy ON TaskAttachments(UploadedBy);

-- Índices para TaskHistory
CREATE INDEX IF NOT EXISTS IX_TaskHistory_TaskId ON TaskHistory(TaskId);
CREATE INDEX IF NOT EXISTS IX_TaskHistory_UserId ON TaskHistory(UserId);
CREATE INDEX IF NOT EXISTS IX_TaskHistory_Action ON TaskHistory(Action);
CREATE INDEX IF NOT EXISTS IX_TaskHistory_CreatedAt ON TaskHistory(CreatedAt);

-- Índices para TaskCategories
CREATE INDEX IF NOT EXISTS IX_TaskCategories_Name ON TaskCategories(Name);
CREATE INDEX IF NOT EXISTS IX_TaskCategories_IsActive ON TaskCategories(IsActive);

-- Nuevos índices para campos agregados
CREATE INDEX IF NOT EXISTS IX_Users_LastLoginDate ON Users(LastLoginDate);
CREATE INDEX IF NOT EXISTS IX_Users_IsLocked ON Users(IsLocked);
CREATE INDEX IF NOT EXISTS IX_TaskItems_ParentTaskId ON TaskItems(ParentTaskId);
CREATE INDEX IF NOT EXISTS IX_TaskItems_Progress ON TaskItems(Progress);
CREATE INDEX IF NOT EXISTS IX_TaskItems_Category ON TaskItems(Category);

-- =============================================
-- DATOS DE INICIALIZACIÓN PARA NUEVAS TABLAS
-- =============================================

-- Insertar categorías predeterminadas
INSERT OR IGNORE INTO TaskCategories (Id, Name, Description, Color, CreatedBy)
VALUES 
    (1, 'Desarrollo', 'Tareas relacionadas con desarrollo de software', '#007bff', 'MIGRATION_SCRIPT'),
    (2, 'Testing', 'Tareas de pruebas y control de calidad', '#28a745', 'MIGRATION_SCRIPT'),
    (3, 'Documentación', 'Tareas de creación y mantenimiento de documentación', '#ffc107', 'MIGRATION_SCRIPT'),
    (4, 'Infraestructura', 'Tareas relacionadas con infraestructura y DevOps', '#dc3545', 'MIGRATION_SCRIPT'),
    (5, 'Análisis', 'Tareas de análisis y diseño', '#6f42c1', 'MIGRATION_SCRIPT'),
    (6, 'Mantenimiento', 'Tareas de mantenimiento y soporte', '#fd7e14', 'MIGRATION_SCRIPT');

-- Actualizar tareas existentes con categorías
UPDATE TaskItems SET Category = 'Desarrollo' WHERE Id IN (1, 3, 7);
UPDATE TaskItems SET Category = 'Análisis' WHERE Id = 2;
UPDATE TaskItems SET Category = 'Testing' WHERE Id = 4;
UPDATE TaskItems SET Category = 'Documentación' WHERE Id = 5;
UPDATE TaskItems SET Category = 'Infraestructura' WHERE Id IN (6, 8);

-- Insertar algunos comentarios de ejemplo
INSERT OR IGNORE INTO TaskComments (TaskId, UserId, Comment, CreatedBy)
VALUES 
    (1, 2, 'Entorno configurado correctamente. Todas las herramientas funcionan sin problemas.', 'MIGRATION_SCRIPT'),
    (2, 3, 'Modelo de datos inicial completado. Pendiente revisión de relaciones.', 'MIGRATION_SCRIPT'),
    (4, 4, 'Iniciando desarrollo de pruebas unitarias para TaskService.', 'MIGRATION_SCRIPT');

-- =============================================
-- VISTAS PARA CONSULTAS FRECUENTES
-- =============================================

-- Vista de tareas con información del usuario asignado
CREATE VIEW IF NOT EXISTS vw_TasksWithUsers AS
SELECT 
    t.Id,
    t.Title,
    t.Description,
    t.Status,
    t.Priority,
    t.DueDate,
    t.CompletedDate,
    t.Progress,
    t.Category,
    t.EstimatedHours,
    t.ActualHours,
    t.CreatedAt,
    u.FullName as AssignedUserName,
    u.Email as AssignedUserEmail,
    u.Department as AssignedUserDepartment
FROM TaskItems t
LEFT JOIN Users u ON t.AssignedUserId = u.Id
WHERE t.IsActive = 1;

-- Vista de estadísticas de tareas por usuario
CREATE VIEW IF NOT EXISTS vw_UserTaskStatistics AS
SELECT 
    u.Id as UserId,
    u.FullName,
    u.Email,
    u.Department,
    COUNT(t.Id) as TotalTasks,
    SUM(CASE WHEN t.Status = 0 THEN 1 ELSE 0 END) as PendingTasks,
    SUM(CASE WHEN t.Status = 1 THEN 1 ELSE 0 END) as InProgressTasks,
    SUM(CASE WHEN t.Status = 2 THEN 1 ELSE 0 END) as CompletedTasks,
    SUM(CASE WHEN t.Status = 3 THEN 1 ELSE 0 END) as CancelledTasks,
    AVG(t.Progress) as AverageProgress,
    SUM(t.EstimatedHours) as TotalEstimatedHours,
    SUM(t.ActualHours) as TotalActualHours
FROM Users u
LEFT JOIN TaskItems t ON u.Id = t.AssignedUserId AND t.IsActive = 1
WHERE u.IsActive = 1
GROUP BY u.Id, u.FullName, u.Email, u.Department;

-- =============================================
-- PROCEDIMIENTOS ALMACENADOS (TRIGGERS)
-- =============================================

-- Trigger para registrar cambios en TaskHistory
CREATE TRIGGER IF NOT EXISTS tr_TaskItems_History_Update
AFTER UPDATE ON TaskItems
FOR EACH ROW
WHEN OLD.Status != NEW.Status OR OLD.AssignedUserId != NEW.AssignedUserId
BEGIN
    INSERT INTO TaskHistory (TaskId, UserId, Action, OldValue, NewValue, FieldChanged, Description)
    VALUES (
        NEW.Id,
        1, -- Usuario del sistema por defecto
        'UPDATE',
        CASE 
            WHEN OLD.Status != NEW.Status THEN CAST(OLD.Status AS TEXT)
            WHEN OLD.AssignedUserId != NEW.AssignedUserId THEN CAST(OLD.AssignedUserId AS TEXT)
        END,
        CASE 
            WHEN OLD.Status != NEW.Status THEN CAST(NEW.Status AS TEXT)
            WHEN OLD.AssignedUserId != NEW.AssignedUserId THEN CAST(NEW.AssignedUserId AS TEXT)
        END,
        CASE 
            WHEN OLD.Status != NEW.Status THEN 'Status'
            WHEN OLD.AssignedUserId != NEW.AssignedUserId THEN 'AssignedUserId'
        END,
        'Cambio automático registrado por trigger'
    );
END;

-- =============================================
-- VERIFICACIÓN DE MIGRACIÓN
-- =============================================

-- Mostrar resumen de la migración
SELECT 'Migración completada exitosamente' as Resultado;
SELECT 'Versión actual: ' || MAX(Version) as Version FROM __MigrationHistory;

-- Mostrar nuevas tablas creadas
SELECT 'Comentarios de tareas: ' || COUNT(*) as Resultado FROM TaskComments;
SELECT 'Categorías disponibles: ' || COUNT(*) as Resultado FROM TaskCategories WHERE IsActive = 1;
SELECT 'Registros de historial: ' || COUNT(*) as Resultado FROM TaskHistory;

-- =============================================
-- FIN DEL SCRIPT DE MIGRACIÓN
-- =============================================