-- =============================================
-- Script de Respaldo y Restauración
-- TaskManager System
-- Versión: 1.0
-- Fecha: 2024
-- =============================================

-- =============================================
-- COMANDOS DE RESPALDO (SQLite)
-- =============================================

-- Para SQLite, el respaldo se realiza copiando el archivo de base de datos
-- Estos comandos deben ejecutarse desde la línea de comandos del sistema operativo

/*
-- Respaldo completo de la base de datos
-- Windows:
copy "taskmanager.db" "backup\taskmanager_backup_%date:~-4,4%%date:~-10,2%%date:~-7,2%_%time:~0,2%%time:~3,2%%time:~6,2%.db"

-- Linux/Mac:
cp taskmanager.db backup/taskmanager_backup_$(date +%Y%m%d_%H%M%S).db

-- Respaldo con compresión (Linux/Mac):
tar -czf backup/taskmanager_backup_$(date +%Y%m%d_%H%M%S).tar.gz taskmanager.db

-- Respaldo con compresión (Windows con 7-Zip):
7z a backup\taskmanager_backup_%date:~-4,4%%date:~-10,2%%date:~-7,2%.7z taskmanager.db
*/

-- =============================================
-- SCRIPT DE EXPORTACIÓN DE DATOS
-- =============================================

-- Crear tabla de respaldo de configuración
CREATE TABLE IF NOT EXISTS BackupInfo (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    BackupDate DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    BackupType NVARCHAR(50) NOT NULL, -- FULL, INCREMENTAL, DIFFERENTIAL
    Description NVARCHAR(500) NULL,
    FileSize INTEGER NULL,
    RecordCount INTEGER NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'COMPLETED' -- COMPLETED, FAILED, IN_PROGRESS
);

-- =============================================
-- EXPORTACIÓN DE DATOS A CSV
-- =============================================

-- Exportar usuarios (comando para ejecutar desde aplicación)
/*
.headers on
.mode csv
.output backup/users_export.csv
SELECT * FROM Users WHERE IsActive = 1;
.output stdout
*/

-- Exportar tareas (comando para ejecutar desde aplicación)
/*
.headers on
.mode csv
.output backup/tasks_export.csv
SELECT * FROM TaskItems WHERE IsActive = 1;
.output stdout
*/

-- Exportar comentarios (comando para ejecutar desde aplicación)
/*
.headers on
.mode csv
.output backup/comments_export.csv
SELECT * FROM TaskComments WHERE IsActive = 1;
.output stdout
*/

-- =============================================
-- SCRIPT DE VERIFICACIÓN DE INTEGRIDAD
-- =============================================

-- Verificar integridad de la base de datos
PRAGMA integrity_check;

-- Verificar integridad de claves foráneas
PRAGMA foreign_key_check;

-- Estadísticas de la base de datos
PRAGMA database_list;

-- Información de tablas
SELECT 
    name as TableName,
    sql as CreateStatement
FROM sqlite_master 
WHERE type = 'table' 
AND name NOT LIKE 'sqlite_%'
ORDER BY name;

-- Conteo de registros por tabla
SELECT 'Users' as TableName, COUNT(*) as RecordCount FROM Users
UNION ALL
SELECT 'TaskItems' as TableName, COUNT(*) as RecordCount FROM TaskItems
UNION ALL
SELECT 'TaskComments' as TableName, COUNT(*) as RecordCount FROM TaskComments
UNION ALL
SELECT 'TaskAttachments' as TableName, COUNT(*) as RecordCount FROM TaskAttachments
UNION ALL
SELECT 'TaskHistory' as TableName, COUNT(*) as RecordCount FROM TaskHistory
UNION ALL
SELECT 'TaskCategories' as TableName, COUNT(*) as RecordCount FROM TaskCategories;

-- =============================================
-- SCRIPT DE LIMPIEZA DE DATOS ANTIGUOS
-- =============================================

-- Limpiar registros de historial antiguos (más de 1 año)
-- DELETE FROM TaskHistory 
-- WHERE CreatedAt < datetime('now', '-1 year');

-- Limpiar tareas canceladas antiguas (más de 6 meses)
-- UPDATE TaskItems 
-- SET IsActive = 0 
-- WHERE Status = 3 
-- AND UpdatedAt < datetime('now', '-6 months');

-- Limpiar comentarios de tareas inactivas
-- UPDATE TaskComments 
-- SET IsActive = 0 
-- WHERE TaskId IN (SELECT Id FROM TaskItems WHERE IsActive = 0);

-- =============================================
-- SCRIPT DE RESTAURACIÓN DE DATOS
-- =============================================

-- Procedimiento de restauración desde CSV
-- (Estos comandos deben ejecutarse manualmente según sea necesario)

/*
-- Restaurar usuarios desde CSV
.mode csv
.import backup/users_export.csv Users_Temp

-- Verificar datos importados
SELECT COUNT(*) FROM Users_Temp;

-- Insertar datos verificados (evitar duplicados)
INSERT OR IGNORE INTO Users 
SELECT * FROM Users_Temp;

-- Limpiar tabla temporal
DROP TABLE Users_Temp;
*/

-- =============================================
-- SCRIPT DE MIGRACIÓN DE DATOS
-- =============================================

-- Migrar datos de versión anterior (ejemplo)
-- Este script debe adaptarse según las necesidades específicas

/*
-- Ejemplo: Migrar datos de una estructura antigua
INSERT INTO TaskItems (Title, Description, Status, Priority, CreatedAt)
SELECT 
    OldTitle as Title,
    OldDescription as Description,
    CASE OldStatus 
        WHEN 'New' THEN 0
        WHEN 'InProgress' THEN 1
        WHEN 'Done' THEN 2
        ELSE 0
    END as Status,
    CASE OldPriority
        WHEN 'Low' THEN 0
        WHEN 'Normal' THEN 1
        WHEN 'High' THEN 2
        WHEN 'Critical' THEN 3
        ELSE 1
    END as Priority,
    OldCreatedDate as CreatedAt
FROM OldTasksTable
WHERE OldIsActive = 1;
*/

-- =============================================
-- OPTIMIZACIÓN DE BASE DE DATOS
-- =============================================

-- Reindexar todas las tablas
REINDEX;

-- Analizar estadísticas para optimización de consultas
ANALYZE;

-- Compactar base de datos (recuperar espacio)
VACUUM;

-- Verificar configuración de SQLite
PRAGMA compile_options;

-- Configuraciones recomendadas para producción
PRAGMA journal_mode = WAL;
PRAGMA synchronous = NORMAL;
PRAGMA cache_size = 10000;
PRAGMA temp_store = MEMORY;

-- =============================================
-- MONITOREO Y ALERTAS
-- =============================================

-- Consulta para verificar el crecimiento de la base de datos
SELECT 
    datetime('now') as CheckDate,
    (SELECT COUNT(*) FROM Users WHERE IsActive = 1) as ActiveUsers,
    (SELECT COUNT(*) FROM TaskItems WHERE IsActive = 1) as ActiveTasks,
    (SELECT COUNT(*) FROM TaskComments WHERE IsActive = 1) as ActiveComments,
    (SELECT COUNT(*) FROM TaskHistory) as HistoryRecords;

-- Consulta para identificar tareas vencidas
SELECT 
    COUNT(*) as OverdueTasks,
    MIN(DueDate) as OldestOverdueDate
FROM TaskItems 
WHERE IsActive = 1 
AND Status IN (0, 1) 
AND DueDate < datetime('now');

-- Consulta para verificar usuarios inactivos
SELECT 
    COUNT(*) as InactiveUsers,
    MIN(LastLoginDate) as LastLoginDate
FROM Users 
WHERE IsActive = 1 
AND LastLoginDate < datetime('now', '-30 days');

-- =============================================
-- REGISTRO DE RESPALDO
-- =============================================

-- Registrar operación de respaldo
INSERT INTO BackupInfo (BackupType, Description, RecordCount)
VALUES (
    'FULL',
    'Respaldo completo de base de datos ejecutado via script',
    (SELECT SUM(RecordCount) FROM (
        SELECT COUNT(*) as RecordCount FROM Users
        UNION ALL
        SELECT COUNT(*) FROM TaskItems
        UNION ALL
        SELECT COUNT(*) FROM TaskComments
        UNION ALL
        SELECT COUNT(*) FROM TaskAttachments
        UNION ALL
        SELECT COUNT(*) FROM TaskHistory
        UNION ALL
        SELECT COUNT(*) FROM TaskCategories
    ))
);

-- Mostrar información del último respaldo
SELECT 
    'Último respaldo: ' || BackupDate as Info,
    'Tipo: ' || BackupType as Type,
    'Registros: ' || RecordCount as Records
FROM BackupInfo 
ORDER BY BackupDate DESC 
LIMIT 1;

-- =============================================
-- FIN DEL SCRIPT DE RESPALDO Y RESTAURACIÓN
-- =============================================