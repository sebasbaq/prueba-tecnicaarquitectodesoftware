# TaskManager System - Documentación de API

## 📋 Información General

**Versión**: 1.0.0  
**Base URL**: `https://localhost:7000/api`  
**Protocolo**: HTTPS  
**Formato**: JSON  
**Autenticación**: JWT Bearer Token  

## 🔐 Autenticación

### Obtener Token de Acceso

```http
POST /api/auth/login
Content-Type: application/json

{
  "username": "usuario@ejemplo.com",
  "password": "contraseña123"
}
```

**Respuesta Exitosa (200)**:
```json
{
  "success": true,
  "data": {
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "refreshToken": "refresh_token_here",
    "expiresIn": 3600,
    "user": {
      "id": 1,
      "fullName": "Juan Pérez",
      "email": "juan.perez@ejemplo.com",
      "username": "jperez",
      "departamento": "Desarrollo"
    }
  },
  "message": "Login exitoso"
}
```

### Usar Token en Requests

```http
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

## 👥 Endpoints de Usuarios

### Obtener Todos los Usuarios

```http
GET /api/users
Authorization: Bearer {token}
```

**Parámetros de Query**:
- `page` (int, opcional): Número de página (default: 1)
- `pageSize` (int, opcional): Elementos por página (default: 20)
- `search` (string, opcional): Búsqueda por nombre o email
- `department` (string, opcional): Filtrar por departamento
- `isActive` (bool, opcional): Filtrar por estado activo

**Respuesta Exitosa (200)**:
```json
{
  "success": true,
  "data": {
    "items": [
      {
        "id": 1,
        "fullName": "Juan Pérez",
        "email": "juan.perez@ejemplo.com",
        "username": "jperez",
        "departamento": "Desarrollo",
        "isActive": true,
        "createdAt": "2024-01-15T10:30:00Z",
        "lastLoginDate": "2024-01-20T14:25:00Z"
      }
    ],
    "totalCount": 50,
    "page": 1,
    "pageSize": 20,
    "totalPages": 3
  },
  "message": "Usuarios obtenidos exitosamente"
}
```

### Obtener Usuario por ID

```http
GET /api/users/{id}
Authorization: Bearer {token}
```

**Respuesta Exitosa (200)**:
```json
{
  "success": true,
  "data": {
    "id": 1,
    "fullName": "Juan Pérez",
    "email": "juan.perez@ejemplo.com",
    "username": "jperez",
    "departamento": "Desarrollo",
    "isActive": true,
    "createdAt": "2024-01-15T10:30:00Z",
    "lastLoginDate": "2024-01-20T14:25:00Z",
    "assignedTasksCount": 5,
    "completedTasksCount": 12
  },
  "message": "Usuario obtenido exitosamente"
}
```

### Crear Nuevo Usuario

```http
POST /api/users
Authorization: Bearer {token}
Content-Type: application/json

{
  "fullName": "María García",
  "email": "maria.garcia@ejemplo.com",
  "username": "mgarcia",
  "password": "contraseña123",
  "departamento": "Marketing"
}
```

**Respuesta Exitosa (201)**:
```json
{
  "success": true,
  "data": {
    "id": 2,
    "fullName": "María García",
    "email": "maria.garcia@ejemplo.com",
    "username": "mgarcia",
    "departamento": "Marketing",
    "isActive": true,
    "createdAt": "2024-01-20T15:30:00Z"
  },
  "message": "Usuario creado exitosamente"
}
```

### Actualizar Usuario

```http
PUT /api/users/{id}
Authorization: Bearer {token}
Content-Type: application/json

{
  "fullName": "María García López",
  "email": "maria.garcia@ejemplo.com",
  "departamento": "Marketing Digital"
}
```

### Eliminar Usuario (Soft Delete)

```http
DELETE /api/users/{id}
Authorization: Bearer {token}
```

## 📋 Endpoints de Tareas

### Obtener Todas las Tareas

```http
GET /api/tasks
Authorization: Bearer {token}
```

**Parámetros de Query**:
- `page` (int): Número de página
- `pageSize` (int): Elementos por página
- `status` (int): Filtrar por estado (0=Pendiente, 1=EnProgreso, 2=Completada, 3=Cancelada)
- `priority` (int): Filtrar por prioridad (0=Baja, 1=Media, 2=Alta, 3=Crítica)
- `assignedUserId` (int): Filtrar por usuario asignado
- `dueDateFrom` (datetime): Fecha límite desde
- `dueDateTo` (datetime): Fecha límite hasta
- `search` (string): Búsqueda en título y descripción

**Respuesta Exitosa (200)**:
```json
{
  "success": true,
  "data": {
    "items": [
      {
        "id": 1,
        "title": "Implementar autenticación JWT",
        "description": "Desarrollar sistema de autenticación con tokens JWT",
        "status": 1,
        "statusText": "En Progreso",
        "priority": 2,
        "priorityText": "Alta",
        "dueDate": "2024-01-25T23:59:59Z",
        "assignedUserId": 1,
        "assignedUserName": "Juan Pérez",
        "createdById": 1,
        "createdByName": "Juan Pérez",
        "createdAt": "2024-01-15T10:30:00Z",
        "updatedAt": "2024-01-20T14:25:00Z",
        "isOverdue": false,
        "daysUntilDue": 5,
        "commentsCount": 3,
        "attachmentsCount": 1
      }
    ],
    "totalCount": 25,
    "page": 1,
    "pageSize": 20,
    "totalPages": 2
  },
  "message": "Tareas obtenidas exitosamente"
}
```

### Obtener Tarea por ID

```http
GET /api/tasks/{id}
Authorization: Bearer {token}
```

**Respuesta Exitosa (200)**:
```json
{
  "success": true,
  "data": {
    "id": 1,
    "title": "Implementar autenticación JWT",
    "description": "Desarrollar sistema de autenticación con tokens JWT para la aplicación web",
    "status": 1,
    "statusText": "En Progreso",
    "priority": 2,
    "priorityText": "Alta",
    "dueDate": "2024-01-25T23:59:59Z",
    "assignedUserId": 1,
    "assignedUser": {
      "id": 1,
      "fullName": "Juan Pérez",
      "email": "juan.perez@ejemplo.com"
    },
    "createdById": 1,
    "createdBy": {
      "id": 1,
      "fullName": "Juan Pérez",
      "email": "juan.perez@ejemplo.com"
    },
    "createdAt": "2024-01-15T10:30:00Z",
    "updatedAt": "2024-01-20T14:25:00Z",
    "isOverdue": false,
    "daysUntilDue": 5,
    "comments": [
      {
        "id": 1,
        "content": "Iniciando implementación del JWT",
        "userId": 1,
        "userName": "Juan Pérez",
        "createdAt": "2024-01-15T11:00:00Z"
      }
    ],
    "attachments": [
      {
        "id": 1,
        "fileName": "jwt-specification.pdf",
        "fileSize": 1024000,
        "contentType": "application/pdf",
        "uploadedAt": "2024-01-15T11:30:00Z"
      }
    ]
  },
  "message": "Tarea obtenida exitosamente"
}
```

### Crear Nueva Tarea

```http
POST /api/tasks
Authorization: Bearer {token}
Content-Type: application/json

{
  "title": "Implementar dashboard de métricas",
  "description": "Crear dashboard con gráficos de métricas de rendimiento",
  "priority": 2,
  "dueDate": "2024-02-01T23:59:59Z",
  "assignedUserId": 2
}
```

**Respuesta Exitosa (201)**:
```json
{
  "success": true,
  "data": {
    "id": 2,
    "title": "Implementar dashboard de métricas",
    "description": "Crear dashboard con gráficos de métricas de rendimiento",
    "status": 0,
    "statusText": "Pendiente",
    "priority": 2,
    "priorityText": "Alta",
    "dueDate": "2024-02-01T23:59:59Z",
    "assignedUserId": 2,
    "assignedUserName": "María García",
    "createdById": 1,
    "createdByName": "Juan Pérez",
    "createdAt": "2024-01-20T16:00:00Z",
    "updatedAt": "2024-01-20T16:00:00Z"
  },
  "message": "Tarea creada exitosamente"
}
```

### Actualizar Tarea

```http
PUT /api/tasks/{id}
Authorization: Bearer {token}
Content-Type: application/json

{
  "title": "Implementar dashboard de métricas avanzado",
  "description": "Crear dashboard con gráficos interactivos de métricas",
  "priority": 3,
  "dueDate": "2024-01-30T23:59:59Z",
  "assignedUserId": 2
}
```

### Cambiar Estado de Tarea

```http
PATCH /api/tasks/{id}/status
Authorization: Bearer {token}
Content-Type: application/json

{
  "status": 1,
  "comment": "Iniciando desarrollo de la funcionalidad"
}
```

### Asignar Tarea a Usuario

```http
PATCH /api/tasks/{id}/assign
Authorization: Bearer {token}
Content-Type: application/json

{
  "assignedUserId": 3,
  "comment": "Reasignando tarea por disponibilidad"
}
```

### Completar Tarea

```http
PATCH /api/tasks/{id}/complete
Authorization: Bearer {token}
Content-Type: application/json

{
  "comment": "Tarea completada exitosamente"
}
```

### Buscar Tareas

```http
GET /api/tasks/search?query=autenticación&page=1&pageSize=10
Authorization: Bearer {token}
```

### Obtener Estadísticas de Tareas

```http
GET /api/tasks/statistics
Authorization: Bearer {token}
```

**Respuesta Exitosa (200)**:
```json
{
  "success": true,
  "data": {
    "totalTasks": 100,
    "pendingTasks": 25,
    "inProgressTasks": 30,
    "completedTasks": 40,
    "cancelledTasks": 5,
    "overdueTasks": 8,
    "tasksByPriority": {
      "low": 20,
      "medium": 45,
      "high": 30,
      "critical": 5
    },
    "completionRate": 40.0,
    "averageCompletionDays": 5.2
  },
  "message": "Estadísticas obtenidas exitosamente"
}
```

## 💬 Endpoints de Comentarios

### Agregar Comentario a Tarea

```http
POST /api/tasks/{taskId}/comments
Authorization: Bearer {token}
Content-Type: application/json

{
  "content": "Progreso actualizado: 50% completado"
}
```

### Obtener Comentarios de Tarea

```http
GET /api/tasks/{taskId}/comments
Authorization: Bearer {token}
```

### Actualizar Comentario

```http
PUT /api/comments/{id}
Authorization: Bearer {token}
Content-Type: application/json

{
  "content": "Progreso actualizado: 75% completado"
}
```

### Eliminar Comentario

```http
DELETE /api/comments/{id}
Authorization: Bearer {token}
```

## 📎 Endpoints de Adjuntos

### Subir Adjunto a Tarea

```http
POST /api/tasks/{taskId}/attachments
Authorization: Bearer {token}
Content-Type: multipart/form-data

file: [archivo]
description: "Especificación técnica del proyecto"
```

### Obtener Adjuntos de Tarea

```http
GET /api/tasks/{taskId}/attachments
Authorization: Bearer {token}
```

### Descargar Adjunto

```http
GET /api/attachments/{id}/download
Authorization: Bearer {token}
```

### Eliminar Adjunto

```http
DELETE /api/attachments/{id}
Authorization: Bearer {token}
```

## 📊 Endpoints de Reportes

### Reporte de Productividad por Usuario

```http
GET /api/reports/user-productivity?userId={id}&dateFrom=2024-01-01&dateTo=2024-01-31
Authorization: Bearer {token}
```

### Reporte de Tareas por Departamento

```http
GET /api/reports/department-tasks?department=Desarrollo&month=2024-01
Authorization: Bearer {token}
```

### Reporte de Tareas Vencidas

```http
GET /api/reports/overdue-tasks
Authorization: Bearer {token}
```

## 🔔 Endpoints de Notificaciones

### Obtener Notificaciones del Usuario

```http
GET /api/notifications?page=1&pageSize=20&unreadOnly=true
Authorization: Bearer {token}
```

### Marcar Notificación como Leída

```http
PATCH /api/notifications/{id}/read
Authorization: Bearer {token}
```

### Marcar Todas las Notificaciones como Leídas

```http
PATCH /api/notifications/mark-all-read
Authorization: Bearer {token}
```

## ⚙️ Endpoints de Configuración

### Obtener Configuración del Sistema

```http
GET /api/configuration
Authorization: Bearer {token}
```

### Actualizar Configuración

```http
PUT /api/configuration
Authorization: Bearer {token}
Content-Type: application/json

{
  "passwordMinLength": 8,
  "maxLoginAttempts": 5,
  "sessionTimeoutMinutes": 60
}
```

## 📈 Endpoints de Métricas

### Obtener Métricas del Dashboard

```http
GET /api/metrics/dashboard
Authorization: Bearer {token}
```

### Obtener Métricas de Rendimiento

```http
GET /api/metrics/performance?period=7days
Authorization: Bearer {token}
```

## 🚨 Códigos de Estado HTTP

| Código | Descripción | Uso |
|--------|-------------|-----|
| 200 | OK | Operación exitosa |
| 201 | Created | Recurso creado exitosamente |
| 204 | No Content | Operación exitosa sin contenido |
| 400 | Bad Request | Datos de entrada inválidos |
| 401 | Unauthorized | Token de autenticación inválido o ausente |
| 403 | Forbidden | Sin permisos para la operación |
| 404 | Not Found | Recurso no encontrado |
| 409 | Conflict | Conflicto con el estado actual |
| 422 | Unprocessable Entity | Errores de validación |
| 500 | Internal Server Error | Error interno del servidor |

## 📝 Estructura de Respuesta Estándar

### Respuesta Exitosa
```json
{
  "success": true,
  "data": { /* datos de respuesta */ },
  "message": "Operación exitosa",
  "timestamp": "2024-01-20T16:30:00Z"
}
```

### Respuesta de Error
```json
{
  "success": false,
  "error": {
    "code": "VALIDATION_ERROR",
    "message": "Los datos proporcionados no son válidos",
    "details": [
      {
        "field": "email",
        "message": "El formato del email no es válido"
      }
    ]
  },
  "timestamp": "2024-01-20T16:30:00Z"
}
```

## 🔍 Filtros y Búsqueda

### Operadores de Búsqueda
- `eq`: Igual a
- `ne`: No igual a
- `gt`: Mayor que
- `gte`: Mayor o igual que
- `lt`: Menor que
- `lte`: Menor o igual que
- `contains`: Contiene
- `startswith`: Comienza con
- `endswith`: Termina con

### Ejemplo de Búsqueda Avanzada
```http
GET /api/tasks?filter=status eq 1 and priority gte 2 and title contains 'API'
Authorization: Bearer {token}
```

## 📋 Paginación

Todas las listas utilizan paginación estándar:

**Parámetros**:
- `page`: Número de página (base 1)
- `pageSize`: Elementos por página (máximo 100)

**Respuesta**:
```json
{
  "items": [...],
  "totalCount": 150,
  "page": 1,
  "pageSize": 20,
  "totalPages": 8,
  "hasNextPage": true,
  "hasPreviousPage": false
}
```

## 🔒 Seguridad

### Rate Limiting
- **Autenticación**: 5 intentos por minuto por IP
- **API General**: 100 requests por minuto por usuario
- **Subida de archivos**: 10 archivos por minuto por usuario

### Validaciones
- Todos los inputs son validados y sanitizados
- Protección contra inyección SQL
- Validación de tipos de archivo para adjuntos
- Límite de tamaño de archivo: 10MB

### Headers de Seguridad
```http
X-Content-Type-Options: nosniff
X-Frame-Options: DENY
X-XSS-Protection: 1; mode=block
Strict-Transport-Security: max-age=31536000; includeSubDomains
```

## 📚 Ejemplos de Uso

### Flujo Completo: Crear y Gestionar Tarea

1. **Autenticarse**:
```bash
curl -X POST https://localhost:7000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"admin123"}'
```

2. **Crear tarea**:
```bash
curl -X POST https://localhost:7000/api/tasks \
  -H "Authorization: Bearer {token}" \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Nueva funcionalidad",
    "description": "Implementar nueva funcionalidad",
    "priority": 2,
    "dueDate": "2024-02-01T23:59:59Z",
    "assignedUserId": 2
  }'
```

3. **Actualizar estado**:
```bash
curl -X PATCH https://localhost:7000/api/tasks/1/status \
  -H "Authorization: Bearer {token}" \
  -H "Content-Type: application/json" \
  -d '{"status": 1, "comment": "Iniciando desarrollo"}'
```

4. **Agregar comentario**:
```bash
curl -X POST https://localhost:7000/api/tasks/1/comments \
  -H "Authorization: Bearer {token}" \
  -H "Content-Type: application/json" \
  -d '{"content": "Progreso: 50% completado"}'
```

5. **Completar tarea**:
```bash
curl -X PATCH https://localhost:7000/api/tasks/1/complete \
  -H "Authorization: Bearer {token}" \
  -H "Content-Type: application/json" \
  -d '{"comment": "Tarea completada exitosamente"}'
```

## 🔧 Configuración del Cliente

### Configuración Recomendada
```javascript
// Configuración base para cliente HTTP
const apiClient = {
  baseURL: 'https://localhost:7000/api',
  timeout: 30000,
  headers: {
    'Content-Type': 'application/json',
    'Accept': 'application/json'
  }
};

// Interceptor para token
apiClient.interceptors.request.use(config => {
  const token = localStorage.getItem('authToken');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});
```

---

**Nota**: Esta documentación está basada en la versión 1.0.0 de la API. Para actualizaciones y cambios, consultar el changelog del proyecto.