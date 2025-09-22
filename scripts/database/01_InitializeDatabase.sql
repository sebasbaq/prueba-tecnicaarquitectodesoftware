-- =============================================
-- Script de Inicialización de Base de Datos
-- TaskManager System
-- Versión: 1.0
-- Fecha: 2024
-- =============================================

-- Crear base de datos si no existe (para SQL Server)
-- IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'TaskManagerDB')
-- BEGIN
--     CREATE DATABASE TaskManagerDB;
-- END
-- GO

-- USE TaskManagerDB;
-- GO

-- =============================================
-- TABLAS PRINCIPALES
-- =============================================

-- Tabla de Usuarios
CREATE TABLE IF NOT EXISTS Users (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(255) NOT NULL UNIQUE,
    Username NVARCHAR(50) NULL,
    Department NVARCHAR(100) NULL,
    Position NVARCHAR(100) NULL,
    PhoneNumber NVARCHAR(20) NULL,
    IsActive BOOLEAN NOT NULL DEFAULT 1,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME NULL,
    CreatedBy NVARCHAR(100) NULL,
    UpdatedBy NVARCHAR(100) NULL
);

-- Tabla de Tareas
CREATE TABLE IF NOT EXISTS TaskItems (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Title NVARCHAR(200) NOT NULL,
    Description TEXT NULL,
    Status INTEGER NOT NULL DEFAULT 0, -- 0=Pending, 1=InProgress, 2=Completed, 3=Cancelled
    Priority INTEGER NOT NULL DEFAULT 1, -- 0=Low, 1=Medium, 2=High, 3=Critical
    DueDate DATETIME NULL,
    CompletedDate DATETIME NULL,
    AssignedUserId INTEGER NULL,
    EstimatedHours DECIMAL(5,2) NULL,
    ActualHours DECIMAL(5,2) NULL,
    Tags NVARCHAR(500) NULL,
    IsActive BOOLEAN NOT NULL DEFAULT 1,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME NULL,
    CreatedBy NVARCHAR(100) NULL,
    UpdatedBy NVARCHAR(100) NULL,
    FOREIGN KEY (AssignedUserId) REFERENCES Users(Id)
);

-- =============================================
-- ÍNDICES PARA OPTIMIZACIÓN
-- =============================================

-- Índices en tabla Users
CREATE INDEX IF NOT EXISTS IX_Users_Email ON Users(Email);
CREATE INDEX IF NOT EXISTS IX_Users_IsActive ON Users(IsActive);
CREATE INDEX IF NOT EXISTS IX_Users_Department ON Users(Department);

-- Índices en tabla TaskItems
CREATE INDEX IF NOT EXISTS IX_TaskItems_Status ON TaskItems(Status);
CREATE INDEX IF NOT EXISTS IX_TaskItems_Priority ON TaskItems(Priority);
CREATE INDEX IF NOT EXISTS IX_TaskItems_AssignedUserId ON TaskItems(AssignedUserId);
CREATE INDEX IF NOT EXISTS IX_TaskItems_DueDate ON TaskItems(DueDate);
CREATE INDEX IF NOT EXISTS IX_TaskItems_IsActive ON TaskItems(IsActive);
CREATE INDEX IF NOT EXISTS IX_TaskItems_CreatedAt ON TaskItems(CreatedAt);

-- Índice compuesto para consultas frecuentes
CREATE INDEX IF NOT EXISTS IX_TaskItems_Status_Priority ON TaskItems(Status, Priority);
CREATE INDEX IF NOT EXISTS IX_TaskItems_AssignedUser_Status ON TaskItems(AssignedUserId, Status);

-- =============================================
-- DATOS DE INICIALIZACIÓN
-- =============================================

-- Insertar usuarios de ejemplo
INSERT OR IGNORE INTO Users (Id, FullName, Email, Username, Department, Position, IsActive, CreatedAt, CreatedBy)
VALUES 
    (1, 'Administrador del Sistema', 'admin@taskmanager.com', 'admin', 'TI', 'Administrador', 1, CURRENT_TIMESTAMP, 'SYSTEM'),
    (2, 'Juan Pérez García', 'juan.perez@taskmanager.com', 'jperez', 'Desarrollo', 'Desarrollador Senior', 1, CURRENT_TIMESTAMP, 'SYSTEM'),
    (3, 'María González López', 'maria.gonzalez@taskmanager.com', 'mgonzalez', 'Desarrollo', 'Analista de Sistemas', 1, CURRENT_TIMESTAMP, 'SYSTEM'),
    (4, 'Carlos Rodríguez Martín', 'carlos.rodriguez@taskmanager.com', 'crodriguez', 'QA', 'Tester Senior', 1, CURRENT_TIMESTAMP, 'SYSTEM'),
    (5, 'Ana Fernández Silva', 'ana.fernandez@taskmanager.com', 'afernandez', 'Gestión de Proyectos', 'Project Manager', 1, CURRENT_TIMESTAMP, 'SYSTEM');

-- Insertar tareas de ejemplo
INSERT OR IGNORE INTO TaskItems (Id, Title, Description, Status, Priority, DueDate, AssignedUserId, EstimatedHours, Tags, IsActive, CreatedAt, CreatedBy)
VALUES 
    (1, 'Configurar entorno de desarrollo', 'Instalar y configurar todas las herramientas necesarias para el desarrollo del proyecto', 2, 2, '2024-01-15 17:00:00', 2, 8.0, 'setup,desarrollo,configuracion', 1, CURRENT_TIMESTAMP, 'SYSTEM'),
    (2, 'Diseñar base de datos', 'Crear el modelo de datos y las relaciones entre entidades', 1, 3, '2024-01-20 12:00:00', 3, 16.0, 'database,diseño,modelado', 1, CURRENT_TIMESTAMP, 'SYSTEM'),
    (3, 'Implementar autenticación de usuarios', 'Desarrollar el sistema de login y gestión de sesiones', 0, 2, '2024-01-25 15:00:00', 2, 24.0, 'auth,seguridad,usuarios', 1, CURRENT_TIMESTAMP, 'SYSTEM'),
    (4, 'Crear pruebas unitarias', 'Desarrollar suite completa de pruebas para los servicios principales', 1, 2, '2024-01-22 10:00:00', 4, 12.0, 'testing,calidad,xunit', 1, CURRENT_TIMESTAMP, 'SYSTEM'),
    (5, 'Documentar API REST', 'Crear documentación completa de todos los endpoints de la API', 0, 1, '2024-01-30 16:00:00', 5, 6.0, 'documentacion,api,swagger', 1, CURRENT_TIMESTAMP, 'SYSTEM'),
    (6, 'Optimizar consultas de base de datos', 'Revisar y optimizar las consultas más lentas del sistema', 0, 2, '2024-02-05 14:00:00', 3, 10.0, 'performance,database,optimizacion', 1, CURRENT_TIMESTAMP, 'SYSTEM'),
    (7, 'Implementar notificaciones en tiempo real', 'Configurar SignalR para notificaciones push', 0, 3, '2024-02-10 11:00:00', 2, 20.0, 'signalr,realtime,notificaciones', 1, CURRENT_TIMESTAMP, 'SYSTEM'),
    (8, 'Configurar CI/CD Pipeline', 'Establecer pipeline de integración y despliegue continuo', 0, 2, '2024-02-15 09:00:00', 1, 16.0, 'devops,cicd,automatizacion', 1, CURRENT_TIMESTAMP, 'SYSTEM');

-- =============================================
-- VERIFICACIÓN DE DATOS
-- =============================================

-- Mostrar resumen de datos insertados
SELECT 'Usuarios creados: ' || COUNT(*) as Resultado FROM Users WHERE IsActive = 1;
SELECT 'Tareas creadas: ' || COUNT(*) as Resultado FROM TaskItems WHERE IsActive = 1;

-- Mostrar distribución de tareas por estado
SELECT 
    CASE Status 
        WHEN 0 THEN 'Pendiente'
        WHEN 1 THEN 'En Progreso'
        WHEN 2 THEN 'Completada'
        WHEN 3 THEN 'Cancelada'
    END as Estado,
    COUNT(*) as Cantidad
FROM TaskItems 
WHERE IsActive = 1 
GROUP BY Status;

-- Mostrar distribución de tareas por prioridad
SELECT 
    CASE Priority 
        WHEN 0 THEN 'Baja'
        WHEN 1 THEN 'Media'
        WHEN 2 THEN 'Alta'
        WHEN 3 THEN 'Crítica'
    END as Prioridad,
    COUNT(*) as Cantidad
FROM TaskItems 
WHERE IsActive = 1 
GROUP BY Priority;

PRAGMA foreign_keys = ON;

-- =============================================
-- FIN DEL SCRIPT DE INICIALIZACIÓN
-- =============================================