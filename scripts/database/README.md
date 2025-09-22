# Scripts de Base de Datos - TaskManager System

Este directorio contiene todos los scripts SQL necesarios para la inicialización, migración, respaldo y mantenimiento de la base de datos del sistema TaskManager.

## 📁 Estructura de Scripts

### 1. `01_InitializeDatabase.sql`
**Propósito**: Inicialización completa de la base de datos desde cero.

**Contenido**:
- Creación de todas las tablas principales (Users, TaskItems)
- Definición de índices para optimización
- Datos de inicialización (usuarios y tareas de ejemplo)
- Consultas de verificación

**Cuándo usar**: 
- Primera instalación del sistema
- Recreación completa de la base de datos
- Entornos de desarrollo nuevos

### 2. `02_MigrationScript.sql`
**Propósito**: Migración de versiones y actualización de esquema.

**Contenido**:
- Control de versiones con tabla `__MigrationHistory`
- Migración de v1.0 a v1.1 con nuevas funcionalidades
- Nuevas tablas: TaskComments, TaskAttachments, TaskHistory, TaskCategories
- Vistas optimizadas y triggers automáticos
- Datos de referencia adicionales

**Cuándo usar**:
- Actualización de versiones existentes
- Aplicación de nuevas funcionalidades
- Migración de datos entre versiones

### 3. `03_BackupRestore.sql`
**Propósito**: Respaldo, restauración y recuperación de datos.

**Contenido**:
- Comandos de respaldo para diferentes sistemas operativos
- Scripts de exportación a CSV
- Verificación de integridad de datos
- Procedimientos de restauración
- Limpieza de datos antiguos
- Optimización y compactación

**Cuándo usar**:
- Respaldos programados
- Migración entre servidores
- Recuperación ante desastres
- Mantenimiento preventivo

### 4. `04_MaintenanceConfig.sql`
**Propósito**: Configuración del sistema y mantenimiento operativo.

**Contenido**:
- Configuración optimizada de SQLite
- Tabla de configuración del sistema
- Sistema de logging y métricas
- Vistas de monitoreo
- Alertas automáticas
- Procedimientos de diagnóstico

**Cuándo usar**:
- Configuración inicial del sistema
- Monitoreo de rendimiento
- Mantenimiento rutinario
- Resolución de problemas

## 🚀 Guía de Uso

### Instalación Inicial

1. **Primera instalación**:
   ```bash
   # Ejecutar en orden:
   sqlite3 taskmanager.db < 01_InitializeDatabase.sql
   sqlite3 taskmanager.db < 04_MaintenanceConfig.sql
   ```

2. **Verificar instalación**:
   ```sql
   -- Conectar a la base de datos y ejecutar:
   SELECT name FROM sqlite_master WHERE type='table';
   SELECT COUNT(*) FROM Users;
   SELECT COUNT(*) FROM TaskItems;
   ```

### Migración de Versiones

1. **Aplicar migración**:
   ```bash
   sqlite3 taskmanager.db < 02_MigrationScript.sql
   ```

2. **Verificar migración**:
   ```sql
   SELECT * FROM __MigrationHistory ORDER BY AppliedDate DESC;
   ```

### Respaldo y Restauración

1. **Respaldo completo** (Windows):
   ```cmd
   copy taskmanager.db backup\taskmanager_backup_%date:~-4,4%%date:~-10,2%%date:~-7,2%.db
   ```

2. **Respaldo completo** (Linux/Mac):
   ```bash
   cp taskmanager.db backup/taskmanager_backup_$(date +%Y%m%d_%H%M%S).db
   ```

3. **Exportar datos específicos**:
   ```bash
   sqlite3 taskmanager.db < 03_BackupRestore.sql
   ```

### Mantenimiento Rutinario

1. **Optimización semanal**:
   ```sql
   PRAGMA optimize;
   VACUUM;
   ANALYZE;
   ```

2. **Limpieza de logs antiguos**:
   ```sql
   DELETE FROM SystemLogs WHERE CreatedAt < datetime('now', '-30 days');
   DELETE FROM PerformanceMetrics WHERE Timestamp < datetime('now', '-7 days');
   ```

3. **Verificación de integridad**:
   ```sql
   PRAGMA integrity_check;
   PRAGMA foreign_key_check;
   ```

## 📊 Monitoreo y Diagnóstico

### Consultas de Estado

```sql
-- Estado general de la base de datos
SELECT 
    'Database Size' as Metric,
    CAST((page_count * page_size) / 1024.0 / 1024.0 AS DECIMAL(10,2)) || ' MB' as Value
FROM pragma_page_count(), pragma_page_size();

-- Estadísticas de usuarios activos
SELECT COUNT(*) as ActiveUsers FROM Users WHERE IsActive = 1;

-- Tareas por estado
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
```

### Vistas de Monitoreo Disponibles

- `V_ActiveConfiguration`: Configuración actual del sistema
- `V_RecentLogs`: Logs de las últimas 24 horas
- `V_HourlyPerformanceMetrics`: Métricas de rendimiento por hora
- `V_TaskSummary`: Resumen de tareas por usuario
- `V_UserActivity`: Actividad reciente de usuarios

## ⚙️ Configuración del Sistema

### Parámetros Principales

| Categoría | Parámetro | Valor por Defecto | Descripción |
|-----------|-----------|-------------------|-------------|
| Security | PasswordMinLength | 8 | Longitud mínima de contraseña |
| Security | MaxLoginAttempts | 5 | Máximo intentos de login |
| Tasks | DefaultPriority | 1 | Prioridad por defecto (Media) |
| Performance | PageSize | 20 | Elementos por página |
| Database | AutoBackupEnabled | true | Respaldo automático |

### Modificar Configuración

```sql
-- Cambiar configuración
UPDATE SystemConfiguration 
SET ConfigValue = 'nuevo_valor' 
WHERE ConfigKey = 'parametro_clave';

-- Consultar configuración
SELECT * FROM V_ActiveConfiguration WHERE Category = 'Security';
```

## 🔧 Resolución de Problemas

### Problemas Comunes

1. **Base de datos bloqueada**:
   ```sql
   PRAGMA busy_timeout = 30000;
   ```

2. **Rendimiento lento**:
   ```sql
   PRAGMA optimize;
   ANALYZE;
   ```

3. **Espacio en disco**:
   ```sql
   VACUUM;
   ```

4. **Verificar integridad**:
   ```sql
   PRAGMA integrity_check;
   ```

### Logs de Error

```sql
-- Ver errores recientes
SELECT * FROM V_RecentLogs WHERE LogLevel IN ('ERROR', 'FATAL');

-- Estadísticas de errores
SELECT 
    Category,
    COUNT(*) as ErrorCount,
    MAX(CreatedAt) as LastError
FROM SystemLogs 
WHERE LogLevel = 'ERROR' 
AND CreatedAt >= datetime('now', '-24 hours')
GROUP BY Category;
```

## 📋 Lista de Verificación

### Instalación Nueva
- [ ] Ejecutar `01_InitializeDatabase.sql`
- [ ] Ejecutar `04_MaintenanceConfig.sql`
- [ ] Verificar creación de tablas
- [ ] Confirmar datos de inicialización
- [ ] Probar conectividad desde aplicación

### Migración
- [ ] Respaldar base de datos actual
- [ ] Ejecutar `02_MigrationScript.sql`
- [ ] Verificar tabla `__MigrationHistory`
- [ ] Probar funcionalidades nuevas
- [ ] Validar integridad de datos

### Mantenimiento Mensual
- [ ] Ejecutar respaldo completo
- [ ] Limpiar logs antiguos
- [ ] Optimizar base de datos (`VACUUM`, `ANALYZE`)
- [ ] Revisar métricas de rendimiento
- [ ] Verificar alertas del sistema

## 🔗 Referencias

- [SQLite Documentation](https://www.sqlite.org/docs.html)
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)
- [ASP.NET Core Data Protection](https://docs.microsoft.com/en-us/aspnet/core/security/data-protection/)

## 📞 Soporte

Para problemas técnicos o consultas sobre los scripts:
1. Revisar logs del sistema en `SystemLogs`
2. Ejecutar consultas de diagnóstico
3. Consultar documentación de la aplicación
4. Contactar al equipo de desarrollo

---

**Nota**: Siempre realizar respaldos antes de ejecutar scripts de migración o mantenimiento en entornos de producción.