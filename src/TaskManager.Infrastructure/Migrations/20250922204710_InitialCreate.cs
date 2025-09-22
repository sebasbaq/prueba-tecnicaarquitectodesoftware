using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskManager.Infrastructure.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FullName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false, comment: "Nombre completo del usuario"),
                    Email = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false, comment: "Dirección de correo electrónico"),
                    Username = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true, comment: "Nombre de usuario para el sistema"),
                    Department = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true, comment: "Departamento o área de trabajo"),
                    Position = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true, comment: "Cargo o posición en la organización"),
                    PhoneNumber = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true, comment: "Número de teléfono"),
                    LastLoginAt = table.Column<DateTime>(type: "TEXT", nullable: true, comment: "Fecha de último acceso al sistema"),
                    IsActiveUser = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true, comment: "Indica si el usuario está activo"),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false, defaultValueSql: "datetime('now')", comment: "Fecha de creación del registro"),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false, defaultValueSql: "datetime('now')", comment: "Fecha de última actualización"),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true, comment: "Indica si el registro está activo")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tasks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false, comment: "Título descriptivo de la tarea"),
                    Description = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true, comment: "Descripción detallada de la tarea"),
                    Status = table.Column<int>(type: "INTEGER", nullable: false, comment: "Estado actual de la tarea"),
                    Priority = table.Column<int>(type: "INTEGER", nullable: false, comment: "Prioridad de la tarea"),
                    DueDate = table.Column<DateTime>(type: "TEXT", nullable: true, comment: "Fecha límite para completar la tarea"),
                    CompletedAt = table.Column<DateTime>(type: "TEXT", nullable: true, comment: "Fecha en que se completó la tarea"),
                    AssignedUserId = table.Column<int>(type: "INTEGER", nullable: true),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true, comment: "Notas adicionales sobre la tarea"),
                    ProgressPercentage = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0, comment: "Porcentaje de progreso (0-100)"),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false, defaultValueSql: "datetime('now')", comment: "Fecha de creación del registro"),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false, defaultValueSql: "datetime('now')", comment: "Fecha de última actualización"),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true, comment: "Indica si el registro está activo")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tasks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tasks_Users_AssignedUserId",
                        column: x => x.AssignedUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Department", "Email", "FullName", "IsActive", "IsActiveUser", "LastLoginAt", "PhoneNumber", "Position", "UpdatedAt", "Username" },
                values: new object[] { 1, new DateTime(2025, 9, 22, 20, 47, 10, 315, DateTimeKind.Utc).AddTicks(8628), "Desarrollo", "juan.perez@taskmanager.com", "Juan Pérez", true, true, null, "+57 300 123 4567", "Desarrollador Senior", new DateTime(2025, 9, 22, 20, 47, 10, 315, DateTimeKind.Utc).AddTicks(8629), "jperez" });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Department", "Email", "FullName", "IsActive", "IsActiveUser", "LastLoginAt", "PhoneNumber", "Position", "UpdatedAt", "Username" },
                values: new object[] { 2, new DateTime(2025, 9, 22, 20, 47, 10, 315, DateTimeKind.Utc).AddTicks(8631), "Diseño", "maria.garcia@taskmanager.com", "María García", true, true, null, "+57 301 234 5678", "Diseñadora UX/UI", new DateTime(2025, 9, 22, 20, 47, 10, 315, DateTimeKind.Utc).AddTicks(8631), "mgarcia" });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Department", "Email", "FullName", "IsActive", "IsActiveUser", "LastLoginAt", "PhoneNumber", "Position", "UpdatedAt", "Username" },
                values: new object[] { 3, new DateTime(2025, 9, 22, 20, 47, 10, 315, DateTimeKind.Utc).AddTicks(8633), "Gestión de Proyectos", "carlos.rodriguez@taskmanager.com", "Carlos Rodríguez", true, true, null, "+57 302 345 6789", "Project Manager", new DateTime(2025, 9, 22, 20, 47, 10, 315, DateTimeKind.Utc).AddTicks(8633), "crodriguez" });

            migrationBuilder.InsertData(
                table: "Tasks",
                columns: new[] { "Id", "AssignedUserId", "CompletedAt", "CreatedAt", "Description", "DueDate", "IsActive", "Notes", "Priority", "ProgressPercentage", "Status", "Title", "UpdatedAt" },
                values: new object[] { 1, 1, null, new DateTime(2025, 9, 19, 20, 47, 10, 315, DateTimeKind.Utc).AddTicks(8748), "Desarrollar el sistema de login y registro de usuarios con JWT", new DateTime(2025, 9, 29, 20, 47, 10, 315, DateTimeKind.Utc).AddTicks(8742), true, "Ya se completó la configuración básica de JWT", 3, 60, 2, "Implementar autenticación de usuarios", new DateTime(2025, 9, 22, 18, 47, 10, 315, DateTimeKind.Utc).AddTicks(8749) });

            migrationBuilder.InsertData(
                table: "Tasks",
                columns: new[] { "Id", "AssignedUserId", "CompletedAt", "CreatedAt", "Description", "DueDate", "IsActive", "Notes", "Priority", "ProgressPercentage", "Status", "Title", "UpdatedAt" },
                values: new object[] { 2, 2, new DateTime(2025, 9, 21, 20, 47, 10, 315, DateTimeKind.Utc).AddTicks(8751), new DateTime(2025, 9, 17, 20, 47, 10, 315, DateTimeKind.Utc).AddTicks(8752), "Crear mockups y prototipos para el dashboard principal", new DateTime(2025, 9, 21, 20, 47, 10, 315, DateTimeKind.Utc).AddTicks(8751), true, "Diseño aprobado por el cliente", 2, 100, 3, "Diseñar interfaz de dashboard", new DateTime(2025, 9, 21, 20, 47, 10, 315, DateTimeKind.Utc).AddTicks(8752) });

            migrationBuilder.InsertData(
                table: "Tasks",
                columns: new[] { "Id", "AssignedUserId", "CompletedAt", "CreatedAt", "Description", "DueDate", "IsActive", "Notes", "Priority", "Status", "Title", "UpdatedAt" },
                values: new object[] { 3, 3, null, new DateTime(2025, 9, 21, 20, 47, 10, 315, DateTimeKind.Utc).AddTicks(8754), "Organizar las tareas del próximo sprint y asignar recursos", new DateTime(2025, 9, 24, 20, 47, 10, 315, DateTimeKind.Utc).AddTicks(8753), true, "Pendiente de reunión con el equipo", 3, 1, "Planificar sprint de desarrollo", new DateTime(2025, 9, 21, 20, 47, 10, 315, DateTimeKind.Utc).AddTicks(8755) });

            migrationBuilder.InsertData(
                table: "Tasks",
                columns: new[] { "Id", "AssignedUserId", "CompletedAt", "CreatedAt", "Description", "DueDate", "IsActive", "Notes", "Priority", "Status", "Title", "UpdatedAt" },
                values: new object[] { 4, 1, null, new DateTime(2025, 9, 22, 20, 47, 10, 315, DateTimeKind.Utc).AddTicks(8756), "Revisar y optimizar las consultas más lentas del sistema", new DateTime(2025, 10, 6, 20, 47, 10, 315, DateTimeKind.Utc).AddTicks(8756), true, null, 1, 1, "Optimizar consultas de base de datos", new DateTime(2025, 9, 22, 20, 47, 10, 315, DateTimeKind.Utc).AddTicks(8757) });

            migrationBuilder.InsertData(
                table: "Tasks",
                columns: new[] { "Id", "AssignedUserId", "CompletedAt", "CreatedAt", "Description", "DueDate", "IsActive", "Notes", "Priority", "ProgressPercentage", "Status", "Title", "UpdatedAt" },
                values: new object[] { 5, 1, null, new DateTime(2025, 9, 20, 20, 47, 10, 315, DateTimeKind.Utc).AddTicks(8758), "Desarrollar sistema de notificaciones en tiempo real con SignalR", new DateTime(2025, 10, 2, 20, 47, 10, 315, DateTimeKind.Utc).AddTicks(8758), true, "Configuración inicial de SignalR completada", 2, 25, 2, "Implementar notificaciones push", new DateTime(2025, 9, 22, 16, 47, 10, 315, DateTimeKind.Utc).AddTicks(8759) });

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_AssignedUserId",
                table: "Tasks",
                column: "AssignedUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_CreatedAt",
                table: "Tasks",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_DueDate",
                table: "Tasks",
                column: "DueDate");

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_Priority",
                table: "Tasks",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_Status",
                table: "Tasks",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Department",
                table: "Users",
                column: "Department");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email_Unique",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_IsActiveUser",
                table: "Users",
                column: "IsActiveUser");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username_Unique",
                table: "Users",
                column: "Username",
                unique: true,
                filter: "Username IS NOT NULL");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Tasks");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
