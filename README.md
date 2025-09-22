# 📋 TaskManager System

Sistema integral de gestión de tareas empresariales desarrollado con **ASP.NET Core 8.0** y **Blazor Server**, implementando arquitectura limpia y las mejores prácticas de desarrollo.

## 🚀 Características Principales

### ✨ Funcionalidades Core
- **Gestión Completa de Tareas**: Crear, editar, eliminar y organizar tareas
- **Sistema de Usuarios**: Autenticación, autorización y gestión de perfiles
- **Dashboard Interactivo**: Métricas en tiempo real y visualización de datos
- **Notificaciones**: Sistema de alertas y notificaciones push con SignalR
- **Búsqueda Avanzada**: Filtros inteligentes y búsqueda full-text
- **Reportes**: Generación de reportes en PDF y Excel
- **Audit Trail**: Seguimiento completo de cambios y actividades

### 🛠️ Stack Tecnológico
- **Backend**: ASP.NET Core 8.0, Web API, SignalR
- **Frontend**: Blazor Server, Bootstrap 5, JavaScript Interop
- **Base de Datos**: Entity Framework Core 8.0, SQLite/SQL Server
- **Testing**: xUnit, Moq, FluentAssertions
- **Logging**: Serilog con structured logging
- **Arquitectura**: Clean Architecture, CQRS, Repository Pattern

## 📁 Estructura del Proyecto

```
TaskManager.Solution/
├── src/
│   ├── TaskManager.Domain/          # Entidades y reglas de negocio
│   ├── TaskManager.Application/     # Casos de uso y DTOs
│   ├── TaskManager.Infrastructure/  # Data access y servicios externos
│   └── TaskManager.Web/            # Blazor Server UI
├── tests/
│   ├── TaskManager.UnitTests/       # Pruebas unitarias
│   └── TaskManager.IntegrationTests/ # Pruebas de integración
├── scripts/
│   └── database/                   # Scripts SQL de inicialización
└── docs/                          # Documentación completa
```

## 🔧 Instalación y Configuración

### Prerrequisitos

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) o [VS Code](https://code.visualstudio.com/)
- [Git](https://git-scm.com/)
- SQL Server (opcional, usa SQLite por defecto)

### Instalación Rápida

1. **Clonar el repositorio**
   ```bash
   git clone https://github.com/company/taskmanager-system.git
   cd taskmanager-system
   ```

2. **Restaurar dependencias**
   ```bash
   dotnet restore
   ```

3. **Configurar base de datos**
   ```bash
   dotnet ef database update --project src/TaskManager.Infrastructure
   ```

4. **Ejecutar pruebas**
   ```bash
   dotnet test
   ```

5. **Iniciar la aplicación**
   ```bash
   dotnet run --project src/TaskManager.Web
   ```

6. **Abrir en el navegador**
   ```
   https://localhost:7000
   ```

### Configuración Avanzada

#### Variables de Entorno

Crear archivo `appsettings.Development.json` en `src/TaskManager.Web/`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=taskmanager.db"
  },
  "JwtSettings": {
    "SecretKey": "your-super-secret-key-for-development",
    "Issuer": "TaskManager",
    "Audience": "TaskManager.Users",
    "ExpirationMinutes": 60
  },
  "EmailSettings": {
    "SmtpServer": "smtp.gmail.com",
    "SmtpPort": 587,
    "Username": "your-email@gmail.com",
    "Password": "your-app-password",
    "FromEmail": "noreply@taskmanager.com",
    "FromName": "TaskManager System"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

#### Base de Datos SQL Server

Para usar SQL Server en lugar de SQLite:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=TaskManagerDb;Trusted_Connection=true;MultipleActiveResultSets=true"
  }
}
```

## 🎯 Uso Rápido

### Usuarios por Defecto

El sistema incluye usuarios de prueba:

| Usuario | Contraseña | Rol |
|---------|------------|-----|
| admin | admin123 | Administrador |
| user1 | password123 | Usuario |
| user2 | password123 | Usuario |

### Funcionalidades Principales

1. **Dashboard**: Vista general con métricas y gráficos
2. **Gestión de Tareas**: CRUD completo con filtros avanzados
3. **Perfil de Usuario**: Configuración personal y preferencias
4. **Reportes**: Generación de informes personalizados
5. **Configuración**: Administración del sistema

## 🧪 Testing

### Ejecutar Todas las Pruebas

```bash
# Pruebas unitarias
dotnet test tests/TaskManager.UnitTests

# Pruebas de integración
dotnet test tests/TaskManager.IntegrationTests

# Todas las pruebas con cobertura
dotnet test --collect:"XPlat Code Coverage"
```

### Cobertura de Código

```bash
# Instalar herramienta de reportes
dotnet tool install -g dotnet-reportgenerator-globaltool

# Generar reporte de cobertura
reportgenerator -reports:"**/coverage.cobertura.xml" -targetdir:"coverage-report" -reporttypes:Html
```

## 🐳 Docker

### Construcción y Ejecución

```bash
# Construir imagen
docker build -t taskmanager:latest .

# Ejecutar contenedor
docker run -d -p 8080:80 --name taskmanager taskmanager:latest

# Con Docker Compose
docker-compose up -d
```

### Variables de Entorno para Docker

```bash
# .env file
JWT_SECRET_KEY=your-production-secret-key
SQL_SERVER_PASSWORD=YourStrong!Passw0rd
SMTP_SERVER=smtp.gmail.com
SMTP_PORT=587
SMTP_USERNAME=your-email@gmail.com
SMTP_PASSWORD=your-app-password
```

## 📊 Monitoreo

### Health Checks

- **General**: `/health`
- **Readiness**: `/health/ready`
- **Liveness**: `/health/live`

### Logging

Los logs se almacenan en:
- **Consola**: Desarrollo
- **Archivos**: `logs/taskmanager-{fecha}.log`
- **Seq**: `http://localhost:5341` (opcional)

### Métricas

- **Application Insights**: Telemetría y métricas personalizadas
- **Performance Counters**: Monitoreo de rendimiento
- **Custom Metrics**: Métricas específicas del negocio

## 📚 Documentación

### Documentación Completa

- [📖 **Guía de Usuario**](docs/User_Guide.md) - Manual completo para usuarios finales
- [🔧 **Documentación Técnica**](docs/Technical_Documentation.md) - Arquitectura y desarrollo
- [🌐 **API Documentation**](docs/API_Documentation.md) - Referencia completa de la API
- [💾 **Scripts de Base de Datos**](scripts/database/README.md) - Inicialización y migración

### API Reference

La documentación interactiva de la API está disponible en:
- **Swagger UI**: `https://localhost:7000/swagger`
- **OpenAPI Spec**: `https://localhost:7000/swagger/v1/swagger.json`

## 🤝 Contribución

### Proceso de Desarrollo

1. **Fork** el repositorio
2. **Crear** una rama feature (`git checkout -b feature/nueva-funcionalidad`)
3. **Commit** los cambios (`git commit -am 'Agregar nueva funcionalidad'`)
4. **Push** a la rama (`git push origin feature/nueva-funcionalidad`)
5. **Crear** un Pull Request

### Estándares de Código

- **C# Coding Guidelines**: Seguir convenciones de Microsoft
- **Clean Code**: Principios SOLID, DRY, KISS
- **Testing**: Cobertura mínima del 80%
- **Documentation**: Documentar APIs y funcionalidades complejas

### Commit Messages

```bash
# Formato: <tipo>(<scope>): <descripción>

feat(tasks): agregar funcionalidad de búsqueda avanzada
fix(auth): corregir validación de JWT tokens
docs(api): actualizar documentación de endpoints
test(services): agregar pruebas unitarias para TaskService
```

## 🔒 Seguridad

### Características de Seguridad

- **Autenticación JWT**: Tokens seguros con expiración
- **Autorización basada en roles**: Control granular de accesos
- **Validación de entrada**: Sanitización y validación completa
- **HTTPS obligatorio**: Comunicación encriptada
- **Rate Limiting**: Protección contra ataques de fuerza bruta
- **CORS configurado**: Política de origen cruzado segura

### Reportar Vulnerabilidades

Para reportar vulnerabilidades de seguridad, envía un email a: security@company.com

## 📈 Performance

### Optimizaciones Implementadas

- **Caching estratégico**: Memory cache y Redis
- **Paginación eficiente**: Lazy loading y virtual scrolling
- **Compresión**: Gzip para respuestas HTTP
- **CDN**: Assets estáticos optimizados
- **Database indexing**: Índices optimizados para consultas frecuentes

### Métricas de Performance

- **Tiempo de respuesta**: < 200ms para operaciones CRUD
- **Throughput**: > 1000 requests/segundo
- **Disponibilidad**: 99.9% uptime
- **Escalabilidad**: Horizontal scaling ready

## 🆘 Soporte y Ayuda

### Resolución de Problemas

1. **Verificar prerrequisitos**: .NET 8.0 SDK instalado
2. **Revisar logs**: `logs/taskmanager-{fecha}.log`
3. **Verificar configuración**: `appsettings.json`
4. **Ejecutar health checks**: `/health`

### Problemas Comunes

| Problema | Solución |
|----------|----------|
| Error de conexión a BD | Verificar connection string |
| JWT token inválido | Revisar configuración de JwtSettings |
| Error 404 en API | Verificar routing y controllers |
| Problemas de CORS | Configurar política CORS |

### Contacto

- **Issues**: [GitHub Issues](https://github.com/company/taskmanager-system/issues)
- **Discussions**: [GitHub Discussions](https://github.com/company/taskmanager-system/discussions)
- **Email**: support@company.com
- **Documentation**: docs@company.com

## 📄 Licencia

Este proyecto está licenciado bajo la [MIT License](LICENSE) - ver el archivo LICENSE para más detalles.

## 🙏 Agradecimientos

- **Microsoft**: Por el excelente framework .NET
- **Blazor Community**: Por los componentes y recursos
- **Contributors**: A todos los desarrolladores que han contribuido

---

## 🚀 Roadmap

### Versión 1.1 (Q1 2024)
- [ ] Integración con Microsoft Teams
- [ ] Notificaciones móviles (PWA)
- [ ] Dashboard personalizable
- [ ] Exportación avanzada de datos

### Versión 1.2 (Q2 2024)
- [ ] Integración con calendarios externos
- [ ] Workflow automation
- [ ] API GraphQL
- [ ] Multi-tenancy support

### Versión 2.0 (Q3 2024)
- [ ] Migración a Blazor WebAssembly
- [ ] Offline support completo
- [ ] Machine Learning para predicciones
- [ ] Integración con IA para automatización

---

**¿Listo para empezar?** 🎯

```bash
git clone https://github.com/company/taskmanager-system.git
cd taskmanager-system
dotnet run --project src/TaskManager.Web
```

¡Visita `https://localhost:7000` y comienza a gestionar tus tareas de manera eficiente! 🚀