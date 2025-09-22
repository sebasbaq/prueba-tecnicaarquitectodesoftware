# TaskManager System - Guía de Usuario

## 📖 Índice

1. [Introducción](#introducción)
2. [Primeros Pasos](#primeros-pasos)
3. [Gestión de Tareas](#gestión-de-tareas)
4. [Gestión de Usuarios](#gestión-de-usuarios)
5. [Dashboard y Reportes](#dashboard-y-reportes)
6. [Notificaciones](#notificaciones)
7. [Configuración](#configuración)
8. [Consejos y Mejores Prácticas](#consejos-y-mejores-prácticas)
9. [Resolución de Problemas](#resolución-de-problemas)
10. [Preguntas Frecuentes](#preguntas-frecuentes)

---

## 🚀 Introducción

### ¿Qué es TaskManager System?

TaskManager System es una aplicación web completa para la gestión de tareas empresariales que permite a los equipos organizar, asignar y dar seguimiento a sus proyectos de manera eficiente.

### Características Principales

- ✅ **Gestión Completa de Tareas**: Crear, asignar, actualizar y completar tareas
- 👥 **Gestión de Usuarios**: Administrar usuarios y permisos
- 📊 **Dashboard Interactivo**: Métricas y estadísticas en tiempo real
- 🔔 **Notificaciones**: Alertas automáticas y recordatorios
- 📱 **Responsive Design**: Acceso desde cualquier dispositivo
- 🔒 **Seguridad Avanzada**: Autenticación y autorización robusta
- 📈 **Reportes Detallados**: Análisis de productividad y rendimiento

### Requisitos del Sistema

**Para Usuarios**:
- Navegador web moderno (Chrome 90+, Firefox 88+, Safari 14+, Edge 90+)
- Conexión a internet estable
- Resolución mínima: 1024x768

**Para Administradores**:
- Acceso a servidor con .NET 8.0+
- Base de datos SQLite/SQL Server
- HTTPS habilitado

---

## 🏁 Primeros Pasos

### 1. Acceso al Sistema

1. **Abrir el navegador** y navegar a la URL del sistema
2. **Pantalla de Login**: Verás la pantalla de inicio de sesión

![Login Screen](images/login-screen.png)

### 2. Iniciar Sesión

1. **Ingresa tus credenciales**:
   - **Usuario**: Tu nombre de usuario o email
   - **Contraseña**: Tu contraseña asignada

2. **Hacer clic en "Iniciar Sesión"**

3. **Primera vez**: Si es tu primer acceso, se te pedirá cambiar la contraseña

### 3. Navegación Principal

Una vez autenticado, verás la interfaz principal:

#### Barra de Navegación Superior
- **Logo/Inicio**: Regresa al dashboard principal
- **Tareas**: Acceso a la gestión de tareas
- **Usuarios**: Gestión de usuarios (solo administradores)
- **Reportes**: Acceso a reportes y estadísticas
- **Notificaciones**: Centro de notificaciones
- **Perfil**: Configuración de usuario y logout

#### Panel Lateral (Opcional)
- **Filtros Rápidos**: Acceso rápido a vistas filtradas
- **Tareas Recientes**: Últimas tareas modificadas
- **Accesos Directos**: Enlaces a funciones frecuentes

---

## 📋 Gestión de Tareas

### Crear Nueva Tarea

1. **Navegar a "Tareas"** en el menú principal
2. **Hacer clic en "Nueva Tarea"** (botón azul con ícono +)
3. **Completar el formulario**:

#### Información Básica
- **Título*** (requerido): Nombre descriptivo de la tarea
- **Descripción**: Detalles adicionales sobre la tarea
- **Prioridad**: Seleccionar nivel de importancia
  - 🟢 **Baja**: Tareas no urgentes
  - 🟡 **Media**: Tareas normales (por defecto)
  - 🟠 **Alta**: Tareas importantes
  - 🔴 **Crítica**: Tareas urgentes

#### Asignación y Fechas
- **Asignar a**: Seleccionar usuario responsable
- **Fecha límite**: Fecha y hora de vencimiento
- **Categoría**: Clasificación de la tarea (opcional)

4. **Guardar**: Hacer clic en "Crear Tarea"

### Visualizar Tareas

#### Vista de Lista
La vista principal muestra todas las tareas en formato de tabla:

| Columna | Descripción |
|---------|-------------|
| **Título** | Nombre de la tarea con enlace a detalles |
| **Estado** | Estado actual (Pendiente/En Progreso/Completada/Cancelada) |
| **Prioridad** | Nivel de importancia con código de colores |
| **Asignado a** | Usuario responsable |
| **Fecha límite** | Fecha de vencimiento |
| **Acciones** | Botones para editar, completar, eliminar |

#### Filtros Disponibles

**Filtro por Estado**:
- 📝 **Pendiente**: Tareas sin iniciar
- ⏳ **En Progreso**: Tareas en desarrollo
- ✅ **Completada**: Tareas finalizadas
- ❌ **Cancelada**: Tareas canceladas

**Filtro por Prioridad**:
- Usar los botones de colores para filtrar por prioridad

**Filtro por Usuario**:
- Seleccionar usuario específico del dropdown

**Búsqueda de Texto**:
- Buscar en título y descripción de tareas

### Editar Tareas

1. **Localizar la tarea** en la lista
2. **Hacer clic en el ícono de edición** (lápiz)
3. **Modificar los campos** necesarios
4. **Guardar cambios**

### Cambiar Estado de Tarea

#### Método 1: Botones Rápidos
- **Iniciar**: Cambiar de "Pendiente" a "En Progreso"
- **Completar**: Marcar como "Completada"
- **Cancelar**: Marcar como "Cancelada"

#### Método 2: Edición Detallada
1. **Abrir la tarea** haciendo clic en el título
2. **Cambiar estado** en el dropdown
3. **Agregar comentario** (opcional pero recomendado)
4. **Guardar cambios**

### Gestión de Comentarios

#### Agregar Comentario
1. **Abrir la tarea** haciendo clic en el título
2. **Scroll hacia abajo** hasta la sección de comentarios
3. **Escribir el comentario** en el área de texto
4. **Hacer clic en "Agregar Comentario"**

#### Ver Historial de Comentarios
- Los comentarios se muestran en orden cronológico
- Cada comentario incluye:
  - Autor del comentario
  - Fecha y hora
  - Contenido del comentario

### Adjuntos de Archivos

#### Subir Archivo
1. **Abrir la tarea**
2. **Ir a la sección "Adjuntos"**
3. **Hacer clic en "Subir Archivo"**
4. **Seleccionar archivo** (máximo 10MB)
5. **Agregar descripción** (opcional)
6. **Confirmar subida**

#### Tipos de Archivo Permitidos
- Documentos: PDF, DOC, DOCX, XLS, XLSX
- Imágenes: JPG, PNG, GIF
- Otros: TXT, ZIP

#### Descargar Archivo
- **Hacer clic en el nombre del archivo** en la lista de adjuntos

---

## 👥 Gestión de Usuarios

*Nota: Esta sección es solo para usuarios con permisos de administrador*

### Crear Nuevo Usuario

1. **Navegar a "Usuarios"** en el menú principal
2. **Hacer clic en "Nuevo Usuario"**
3. **Completar información**:
   - **Nombre completo***
   - **Email*** (será el username)
   - **Nombre de usuario***
   - **Contraseña temporal***
   - **Departamento**
   - **Rol** (Usuario/Administrador)

4. **Guardar usuario**

### Gestionar Usuarios Existentes

#### Ver Lista de Usuarios
- La lista muestra todos los usuarios del sistema
- Información visible: Nombre, Email, Departamento, Estado, Último acceso

#### Editar Usuario
1. **Hacer clic en el ícono de edición**
2. **Modificar información** necesaria
3. **Guardar cambios**

#### Desactivar Usuario
1. **Localizar usuario** en la lista
2. **Hacer clic en "Desactivar"**
3. **Confirmar acción**

*Nota: Los usuarios desactivados no pueden acceder al sistema pero mantienen su historial*

#### Resetear Contraseña
1. **Seleccionar usuario**
2. **Hacer clic en "Resetear Contraseña"**
3. **Se genera contraseña temporal**
4. **Comunicar nueva contraseña al usuario**

---

## 📊 Dashboard y Reportes

### Dashboard Principal

Al iniciar sesión, verás el dashboard con información clave:

#### Métricas Principales
- **Tareas Totales**: Número total de tareas en el sistema
- **Tareas Pendientes**: Tareas sin iniciar
- **Tareas En Progreso**: Tareas actualmente en desarrollo
- **Tareas Completadas**: Tareas finalizadas
- **Tareas Vencidas**: Tareas que pasaron su fecha límite

#### Gráficos Interactivos

**Gráfico de Tareas por Estado**:
- Gráfico de dona mostrando distribución de estados
- Hacer clic en segmentos para filtrar

**Gráfico de Productividad**:
- Línea de tiempo mostrando tareas completadas por día/semana
- Útil para identificar tendencias

**Tareas por Prioridad**:
- Gráfico de barras mostrando distribución por prioridad
- Ayuda a identificar carga de trabajo crítica

#### Widgets Informativos

**Tareas Vencidas**:
- Lista de tareas que pasaron su fecha límite
- Acceso directo para actualizar estado

**Próximos Vencimientos**:
- Tareas que vencen en los próximos 7 días
- Permite planificación proactiva

**Actividad Reciente**:
- Últimas acciones realizadas en el sistema
- Útil para seguimiento de cambios

### Reportes Detallados

#### Reporte de Productividad por Usuario

1. **Navegar a "Reportes"**
2. **Seleccionar "Productividad por Usuario"**
3. **Configurar parámetros**:
   - Rango de fechas
   - Usuario específico o todos
   - Tipo de métricas

**Métricas Incluidas**:
- Tareas completadas por período
- Tiempo promedio de completación
- Tareas vencidas
- Eficiencia general

#### Reporte de Tareas por Departamento

**Información Mostrada**:
- Distribución de tareas por departamento
- Estados de tareas por área
- Carga de trabajo comparativa

#### Reporte de Tendencias

**Análisis Temporal**:
- Evolución de tareas creadas vs completadas
- Identificación de picos de trabajo
- Patrones estacionales

### Exportar Reportes

1. **Generar reporte** con los filtros deseados
2. **Hacer clic en "Exportar"**
3. **Seleccionar formato**:
   - PDF: Para presentaciones
   - Excel: Para análisis adicional
   - CSV: Para importar en otras herramientas

---

## 🔔 Notificaciones

### Tipos de Notificaciones

#### Notificaciones Automáticas
- **Tarea Asignada**: Cuando te asignan una nueva tarea
- **Fecha Límite Próxima**: 24 horas antes del vencimiento
- **Tarea Vencida**: Cuando una tarea pasa su fecha límite
- **Comentario Agregado**: En tareas donde participas
- **Estado Cambiado**: Cuando cambia el estado de tus tareas

#### Notificaciones Manuales
- **Menciones**: Cuando alguien te menciona en un comentario
- **Recordatorios**: Configurados por el usuario

### Centro de Notificaciones

#### Acceder al Centro
1. **Hacer clic en el ícono de campana** en la barra superior
2. **Ver lista de notificaciones** ordenadas por fecha

#### Gestionar Notificaciones
- **Marcar como leída**: Hacer clic en la notificación
- **Marcar todas como leídas**: Botón en la parte superior
- **Eliminar notificación**: Ícono de papelera

### Configurar Preferencias

1. **Ir a Perfil > Configuración**
2. **Sección "Notificaciones"**
3. **Configurar preferencias**:
   - Email: Recibir notificaciones por correo
   - Push: Notificaciones del navegador
   - Frecuencia: Inmediata, diaria, semanal

---

## ⚙️ Configuración

### Configuración de Perfil

#### Información Personal
1. **Ir a Perfil** (ícono de usuario en barra superior)
2. **Seleccionar "Mi Perfil"**
3. **Editar información**:
   - Nombre completo
   - Email de contacto
   - Departamento
   - Teléfono (opcional)

#### Cambiar Contraseña
1. **En Mi Perfil, ir a "Seguridad"**
2. **Hacer clic en "Cambiar Contraseña"**
3. **Completar formulario**:
   - Contraseña actual
   - Nueva contraseña
   - Confirmar nueva contraseña
4. **Guardar cambios**

#### Configuración de Notificaciones
- **Email**: Activar/desactivar notificaciones por correo
- **Push**: Permitir notificaciones del navegador
- **Horario**: Configurar horario para recibir notificaciones

### Configuración del Sistema (Administradores)

#### Configuración General
- **Nombre del sistema**
- **Logo de la empresa**
- **Zona horaria**
- **Idioma por defecto**

#### Configuración de Seguridad
- **Longitud mínima de contraseña**
- **Complejidad requerida**
- **Tiempo de expiración de sesión**
- **Máximo intentos de login**

#### Configuración de Notificaciones
- **Servidor SMTP** para emails
- **Plantillas de notificación**
- **Horarios de envío**

---

## 💡 Consejos y Mejores Prácticas

### Para Usuarios

#### Gestión Eficiente de Tareas
1. **Títulos Descriptivos**: Usar títulos claros y específicos
2. **Prioridades Realistas**: No marcar todo como crítico
3. **Fechas Límite Realistas**: Considerar tiempo necesario
4. **Comentarios Regulares**: Mantener historial de progreso
5. **Adjuntos Organizados**: Usar nombres descriptivos para archivos

#### Organización Personal
1. **Revisar Dashboard Diariamente**: Mantenerse al día con tareas
2. **Actualizar Estados**: Cambiar estados conforme avanza el trabajo
3. **Usar Filtros**: Aprovechar filtros para enfocarse en lo importante
4. **Configurar Notificaciones**: Personalizar según necesidades

### Para Administradores

#### Gestión de Usuarios
1. **Roles Apropiados**: Asignar permisos según responsabilidades
2. **Capacitación**: Entrenar usuarios en el uso del sistema
3. **Monitoreo Regular**: Revisar actividad y productividad
4. **Mantenimiento**: Realizar respaldos y actualizaciones

#### Optimización del Sistema
1. **Revisar Métricas**: Analizar reportes regularmente
2. **Ajustar Configuraciones**: Optimizar según uso real
3. **Feedback de Usuarios**: Recopilar sugerencias de mejora
4. **Documentar Procesos**: Mantener procedimientos actualizados

---

## 🔧 Resolución de Problemas

### Problemas Comunes

#### No Puedo Iniciar Sesión
**Posibles Causas y Soluciones**:
1. **Credenciales Incorrectas**:
   - Verificar usuario y contraseña
   - Contactar administrador para reset

2. **Cuenta Bloqueada**:
   - Esperar tiempo de bloqueo (15 minutos)
   - Contactar administrador

3. **Problemas de Navegador**:
   - Limpiar caché y cookies
   - Probar en navegador diferente
   - Verificar JavaScript habilitado

#### Las Páginas Cargan Lentamente
**Soluciones**:
1. **Verificar Conexión**: Probar velocidad de internet
2. **Limpiar Caché**: Borrar archivos temporales del navegador
3. **Cerrar Pestañas**: Reducir uso de memoria del navegador
4. **Contactar Soporte**: Si el problema persiste

#### No Recibo Notificaciones
**Verificar**:
1. **Configuración de Perfil**: Revisar preferencias de notificación
2. **Permisos del Navegador**: Permitir notificaciones push
3. **Filtros de Email**: Revisar carpeta de spam
4. **Configuración del Sistema**: Contactar administrador

#### Error al Subir Archivos
**Posibles Causas**:
1. **Archivo Muy Grande**: Máximo 10MB por archivo
2. **Tipo No Permitido**: Verificar extensiones permitidas
3. **Conexión Interrumpida**: Intentar nuevamente
4. **Espacio Insuficiente**: Contactar administrador

### Obtener Ayuda

#### Soporte Técnico
1. **Documentación**: Consultar esta guía primero
2. **FAQ**: Revisar preguntas frecuentes
3. **Administrador del Sistema**: Contactar para problemas técnicos
4. **Mesa de Ayuda**: Usar sistema de tickets si está disponible

#### Reportar Errores
**Información a Incluir**:
- Descripción detallada del problema
- Pasos para reproducir el error
- Navegador y versión utilizada
- Capturas de pantalla si es relevante
- Mensaje de error exacto

---

## ❓ Preguntas Frecuentes

### Generales

**P: ¿Puedo acceder al sistema desde mi móvil?**
R: Sí, el sistema es completamente responsive y funciona en dispositivos móviles y tablets.

**P: ¿Se guardan automáticamente los cambios?**
R: No, debes hacer clic en "Guardar" para confirmar los cambios. El sistema te avisará si intentas salir sin guardar.

**P: ¿Puedo recuperar una tarea eliminada?**
R: Las tareas se eliminan de forma "suave", por lo que un administrador puede recuperarlas. Contacta al administrador del sistema.

### Tareas

**P: ¿Puedo asignar una tarea a múltiples usuarios?**
R: Actualmente, cada tarea puede asignarse a un solo usuario. Para trabajo colaborativo, usa comentarios para coordinar.

**P: ¿Hay límite en el número de tareas que puedo crear?**
R: No hay límite técnico, pero se recomienda mantener un número manejable para mejor organización.

**P: ¿Puedo cambiar la fecha límite de una tarea?**
R: Sí, puedes editar la fecha límite en cualquier momento si tienes permisos de edición.

### Notificaciones

**P: ¿Puedo desactivar todas las notificaciones?**
R: Sí, puedes configurar tus preferencias en tu perfil, aunque se recomienda mantener al menos las notificaciones críticas.

**P: ¿Las notificaciones por email son inmediatas?**
R: Las notificaciones por email pueden tener un retraso de hasta 5 minutos dependiendo de la configuración del servidor.

### Seguridad

**P: ¿Cuánto tiempo permanezco conectado?**
R: Por defecto, las sesiones expiran después de 60 minutos de inactividad. Esto puede ser configurado por el administrador.

**P: ¿Puedo acceder desde múltiples dispositivos?**
R: Sí, puedes tener sesiones activas en múltiples dispositivos simultáneamente.

### Reportes

**P: ¿Puedo programar reportes automáticos?**
R: Actualmente los reportes se generan manualmente. Contacta al administrador para opciones de automatización.

**P: ¿Los reportes incluyen tareas eliminadas?**
R: No, los reportes solo incluyen tareas activas a menos que se especifique lo contrario.

---

## 📞 Contacto y Soporte

### Información de Contacto

**Administrador del Sistema**: [admin@empresa.com]
**Soporte Técnico**: [soporte@empresa.com]
**Teléfono de Emergencia**: [+1-234-567-8900]

### Horarios de Soporte

**Lunes a Viernes**: 8:00 AM - 6:00 PM
**Sábados**: 9:00 AM - 2:00 PM
**Domingos y Festivos**: Solo emergencias

### Recursos Adicionales

- **Portal de Documentación**: [docs.taskmanager.com]
- **Videos Tutoriales**: [videos.taskmanager.com]
- **Foro de Usuarios**: [forum.taskmanager.com]
- **Base de Conocimientos**: [kb.taskmanager.com]

---

## 📝 Notas de Versión

**Versión Actual**: 1.0.0
**Fecha de Actualización**: Enero 2024

### Próximas Funcionalidades
- Integración con calendario
- Aplicación móvil nativa
- Plantillas de tareas
- Automatización de flujos de trabajo
- Integración con herramientas externas

---

*Esta guía se actualiza regularmente. Para la versión más reciente, visita el portal de documentación.*