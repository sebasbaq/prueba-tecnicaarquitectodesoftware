-- =============================================
-- Script de Configuración y Mantenimiento
-- TaskManager System
-- Versión: 1.0
-- Fecha: 2024
-- =============================================

-- =============================================
-- CONFIGURACIÓN INICIAL DE SQLITE
-- =============================================

-- Habilitar claves foráneas
PRAGMA foreign_keys = ON;

-- Configurar modo de journal para mejor rendimiento
PRAGMA journal_mode = WAL;

-- Configurar sincronización para balance entre rendimiento y seguridad
PRAGMA synchronous = NORMAL;

-- Configurar tamaño de caché (en páginas, -10000 = ~40MB)
PRAGMA cache_size = -40960;

-- Configurar almacenamiento temporal en memoria
PRAGMA temp_store = MEMORY;

-- Configurar timeout para bloqueos
PRAGMA busy_timeout = 30000;

-- Habilitar optimización automática
PRAGMA optimize;

-- =============================================
-- TABLA DE CONFIGURACIÓN DEL SISTEMA
-- =============================================

CREATE TABLE IF NOT EXISTS SystemConfiguration (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    ConfigKey NVARCHAR(100) NOT NULL UNIQUE,
    ConfigValue NVARCHAR(500) NOT NULL,
    Description NVARCHAR(500) NULL,
    Category NVARCHAR(50) NOT NULL DEFAULT 'General',
    IsActive BOOLEAN NOT NULL DEFAULT 1,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- Índice para búsquedas rápidas de configuración
CREATE INDEX IF NOT EXISTS IX_SystemConfiguration_ConfigKey 
ON SystemConfiguration(ConfigKey) WHERE IsActive = 1;

CREATE INDEX IF NOT EXISTS IX_SystemConfiguration_Category 
ON SystemConfiguration(Category) WHERE IsActive = 1;

-- =============================================
-- CONFIGURACIONES INICIALES DEL SISTEMA
-- =============================================

-- Configuraciones de la aplicación
INSERT OR REPLACE INTO SystemConfiguration (ConfigKey, ConfigValue, Description, Category) VALUES
('App.Name', 'TaskManager System', 'Nombre de la aplicación', 'Application'),
('App.Version', '1.0.0', 'Versión actual de la aplicación', 'Application'),
('App.Environment', 'Development', 'Entorno de ejecución (Development, Staging, Production)', 'Application'),
('App.MaintenanceMode', 'false', 'Modo de mantenimiento activado', 'Application'),

-- Configuraciones de seguridad
('Security.PasswordMinLength', '8', 'Longitud mínima de contraseña', 'Security'),
('Security.PasswordRequireUppercase', 'true', 'Requerir mayúsculas en contraseña', 'Security'),
('Security.PasswordRequireNumbers', 'true', 'Requerir números en contraseña', 'Security'),
('Security.PasswordRequireSpecialChars', 'true', 'Requerir caracteres especiales en contraseña', 'Security'),
('Security.MaxLoginAttempts', '5', 'Máximo número de intentos de login', 'Security'),
('Security.LockoutDurationMinutes', '15', 'Duración del bloqueo en minutos', 'Security'),
('Security.SessionTimeoutMinutes', '60', 'Tiempo de expiración de sesión en minutos', 'Security'),

-- Configuraciones de notificaciones
('Notifications.EmailEnabled', 'true', 'Habilitar notificaciones por email', 'Notifications'),
('Notifications.PushEnabled', 'true', 'Habilitar notificaciones push', 'Notifications'),
('Notifications.TaskDueReminderHours', '24', 'Horas antes del vencimiento para recordatorio', 'Notifications'),
('Notifications.DailyDigestTime', '09:00', 'Hora para envío de resumen diario', 'Notifications'),

-- Configuraciones de tareas
('Tasks.DefaultPriority', '1', 'Prioridad por defecto (0=Baja, 1=Media, 2=Alta, 3=Crítica)', 'Tasks'),
('Tasks.AutoAssignToCreator', 'true', 'Asignar automáticamente al creador', 'Tasks'),
('Tasks.AllowSelfAssignment', 'true', 'Permitir auto-asignación de tareas', 'Tasks'),
('Tasks.MaxAttachmentSizeMB', '10', 'Tamaño máximo de adjuntos en MB', 'Tasks'),
('Tasks.AllowedFileExtensions', '.pdf,.doc,.docx,.xls,.xlsx,.jpg,.png,.gif', 'Extensiones de archivo permitidas', 'Tasks'),

-- Configuraciones de base de datos
('Database.AutoBackupEnabled', 'true', 'Habilitar respaldo automático', 'Database'),
('Database.BackupIntervalHours', '24', 'Intervalo de respaldo en horas', 'Database'),
('Database.RetentionDays', '30', 'Días de retención de respaldos', 'Database'),
('Database.MaintenanceHour', '02:00', 'Hora para mantenimiento automático', 'Database'),

-- Configuraciones de rendimiento
('Performance.PageSize', '20', 'Número de elementos por página', 'Performance'),
('Performance.CacheExpirationMinutes', '30', 'Expiración de caché en minutos', 'Performance'),
('Performance.EnableQueryLogging', 'false', 'Habilitar logging de consultas', 'Performance'),
('Performance.SlowQueryThresholdMs', '1000', 'Umbral para consultas lentas en ms', 'Performance');

-- =============================================
-- TABLA DE LOGS DEL SISTEMA
-- =============================================

CREATE TABLE IF NOT EXISTS SystemLogs (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    LogLevel NVARCHAR(20) NOT NULL, -- DEBUG, INFO, WARN, ERROR, FATAL
    Category NVARCHAR(50) NOT NULL,
    Message NVARCHAR(1000) NOT NULL,
    Exception NVARCHAR(2000) NULL,
    UserId INTEGER NULL,
    IPAddress NVARCHAR(45) NULL,
    UserAgent NVARCHAR(500) NULL,
    RequestPath NVARCHAR(500) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);

-- Índices para logs
CREATE INDEX IF NOT EXISTS IX_SystemLogs_LogLevel ON SystemLogs(LogLevel);
CREATE INDEX IF NOT EXISTS IX_SystemLogs_Category ON SystemLogs(Category);
CREATE INDEX IF NOT EXISTS IX_SystemLogs_CreatedAt ON SystemLogs(CreatedAt);
CREATE INDEX IF NOT EXISTS IX_SystemLogs_UserId ON SystemLogs(UserId);

-- =============================================
-- TABLA DE MÉTRICAS DE RENDIMIENTO
-- =============================================

CREATE TABLE IF NOT EXISTS PerformanceMetrics (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    MetricName NVARCHAR(100) NOT NULL,
    MetricValue DECIMAL(18,4) NOT NULL,
    Unit NVARCHAR(20) NOT NULL, -- ms, seconds, count, percentage, bytes
    Category NVARCHAR(50) NOT NULL,
    Tags NVARCHAR(500) NULL, -- JSON con tags adicionales
    Timestamp DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- Índices para métricas
CREATE INDEX IF NOT EXISTS IX_PerformanceMetrics_MetricName ON PerformanceMetrics(MetricName);
CREATE INDEX IF NOT EXISTS IX_PerformanceMetrics_Category ON PerformanceMetrics(Category);
CREATE INDEX IF NOT EXISTS IX_PerformanceMetrics_Timestamp ON PerformanceMetrics(Timestamp);

-- =============================================
-- FUNCIONES DE MANTENIMIENTO
-- =============================================

-- Trigger para actualizar UpdatedAt en SystemConfiguration
CREATE TRIGGER IF NOT EXISTS TR_SystemConfiguration_UpdatedAt
AFTER UPDATE ON SystemConfiguration
FOR EACH ROW
BEGIN
    UPDATE SystemConfiguration 
    SET UpdatedAt = CURRENT_TIMESTAMP 
    WHERE Id = NEW.Id;
END;

-- =============================================
-- VISTAS DE MONITOREO
-- =============================================

-- Vista de configuración activa
CREATE VIEW IF NOT EXISTS V_ActiveConfiguration AS
SELECT 
    ConfigKey,
    ConfigValue,
    Description,
    Category,
    UpdatedAt
FROM SystemConfiguration 
WHERE IsActive = 1;

-- Vista de logs recientes
CREATE VIEW IF NOT EXISTS V_RecentLogs AS
SELECT 
    LogLevel,
    Category,
    Message,
    u.FullName as UserName,
    IPAddress,
    CreatedAt
FROM SystemLogs sl
LEFT JOIN Users u ON sl.UserId = u.Id
WHERE sl.CreatedAt >= datetime('now', '-24 hours')
ORDER BY sl.CreatedAt DESC;

-- Vista de métricas de rendimiento por hora
CREATE VIEW IF NOT EXISTS V_HourlyPerformanceMetrics AS
SELECT 
    MetricName,
    Category,
    AVG(MetricValue) as AvgValue,
    MIN(MetricValue) as MinValue,
    MAX(MetricValue) as MaxValue,
    COUNT(*) as SampleCount,
    Unit,
    strftime('%Y-%m-%d %H:00:00', Timestamp) as HourBucket
FROM PerformanceMetrics
WHERE Timestamp >= datetime('now', '-24 hours')
GROUP BY MetricName, Category, Unit, strftime('%Y-%m-%d %H:00:00', Timestamp)
ORDER BY HourBucket DESC, MetricName;

-- =============================================
-- PROCEDIMIENTOS DE MANTENIMIENTO
-- =============================================

-- Limpiar logs antiguos (más de 30 días)
-- DELETE FROM SystemLogs WHERE CreatedAt < datetime('now', '-30 days');

-- Limpiar métricas antiguas (más de 7 días)
-- DELETE FROM PerformanceMetrics WHERE Timestamp < datetime('now', '-7 days');

-- Optimizar base de datos
-- PRAGMA optimize;
-- VACUUM;
-- ANALYZE;

-- =============================================
-- CONSULTAS DE DIAGNÓSTICO
-- =============================================

-- Estado general de la base de datos
SELECT 
    'Database Size' as Metric,
    CAST((page_count * page_size) / 1024.0 / 1024.0 AS DECIMAL(10,2)) || ' MB' as Value
FROM pragma_page_count(), pragma_page_size()
UNION ALL
SELECT 
    'WAL Size' as Metric,
    CASE 
        WHEN (SELECT COUNT(*) FROM pragma_wal_checkpoint()) > 0 
        THEN 'WAL Active'
        ELSE 'No WAL'
    END as Value
UNION ALL
SELECT 
    'Foreign Keys' as Metric,
    CASE foreign_keys WHEN 1 THEN 'Enabled' ELSE 'Disabled' END as Value
FROM pragma_foreign_keys()
UNION ALL
SELECT 
    'Journal Mode' as Metric,
    journal_mode as Value
FROM pragma_journal_mode();

-- Estadísticas de tablas principales
SELECT 
    'Users' as TableName,
    (SELECT COUNT(*) FROM Users WHERE IsActive = 1) as ActiveRecords,
    (SELECT COUNT(*) FROM Users WHERE IsActive = 0) as InactiveRecords
UNION ALL
SELECT 
    'Tasks' as TableName,
    (SELECT COUNT(*) FROM TaskItems WHERE IsActive = 1) as ActiveRecords,
    (SELECT COUNT(*) FROM TaskItems WHERE IsActive = 0) as InactiveRecords
UNION ALL
SELECT 
    'Comments' as TableName,
    (SELECT COUNT(*) FROM TaskComments WHERE IsActive = 1) as ActiveRecords,
    (SELECT COUNT(*) FROM TaskComments WHERE IsActive = 0) as InactiveRecords;

-- Logs de errores recientes
SELECT 
    LogLevel,
    Category,
    COUNT(*) as ErrorCount,
    MAX(CreatedAt) as LastOccurrence
FROM SystemLogs 
WHERE LogLevel IN ('ERROR', 'FATAL')
AND CreatedAt >= datetime('now', '-24 hours')
GROUP BY LogLevel, Category
ORDER BY ErrorCount DESC;

-- Configuración actual del sistema
SELECT 
    Category,
    COUNT(*) as ConfigCount
FROM SystemConfiguration 
WHERE IsActive = 1
GROUP BY Category
ORDER BY Category;

-- =============================================
-- INICIALIZACIÓN DE MÉTRICAS
-- =============================================

-- Insertar métricas iniciales de ejemplo
INSERT INTO PerformanceMetrics (MetricName, MetricValue, Unit, Category) VALUES
('DatabaseSize', 0, 'MB', 'Database'),
('ActiveUsers', 0, 'count', 'Users'),
('ActiveTasks', 0, 'count', 'Tasks'),
('SystemUptime', 0, 'seconds', 'System');

-- =============================================
-- CONFIGURACIÓN DE ALERTAS
-- =============================================

-- Tabla para configurar alertas del sistema
CREATE TABLE IF NOT EXISTS SystemAlerts (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    AlertName NVARCHAR(100) NOT NULL UNIQUE,
    AlertType NVARCHAR(50) NOT NULL, -- THRESHOLD, PATTERN, SCHEDULE
    Condition NVARCHAR(500) NOT NULL, -- Condición SQL o expresión
    Threshold DECIMAL(18,4) NULL,
    IsEnabled BOOLEAN NOT NULL DEFAULT 1,
    LastTriggered DATETIME NULL,
    NotificationMethod NVARCHAR(100) NOT NULL DEFAULT 'Email', -- Email, Push, Log
    Recipients NVARCHAR(500) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- Alertas predefinidas
INSERT OR REPLACE INTO SystemAlerts (AlertName, AlertType, Condition, Threshold, NotificationMethod) VALUES
('High Error Rate', 'THRESHOLD', 'SELECT COUNT(*) FROM SystemLogs WHERE LogLevel = ''ERROR'' AND CreatedAt >= datetime(''now'', ''-1 hour'')', 10, 'Email'),
('Database Size Warning', 'THRESHOLD', 'SELECT (page_count * page_size) / 1024.0 / 1024.0 FROM pragma_page_count(), pragma_page_size()', 500, 'Email'),
('Overdue Tasks Alert', 'THRESHOLD', 'SELECT COUNT(*) FROM TaskItems WHERE Status IN (0,1) AND DueDate < datetime(''now'') AND IsActive = 1', 5, 'Push'),
('Inactive Users Warning', 'THRESHOLD', 'SELECT COUNT(*) FROM Users WHERE LastLoginDate < datetime(''now'', ''-30 days'') AND IsActive = 1', 10, 'Email');

-- =============================================
-- FIN DEL SCRIPT DE CONFIGURACIÓN
-- =============================================