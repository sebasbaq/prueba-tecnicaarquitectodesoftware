using Microsoft.EntityFrameworkCore;
using Moq;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;
using TaskManager.Infrastructure.Data;
using TaskManager.Infrastructure.Services;

namespace TaskManager.UnitTests;

public class TaskServiceTests : IDisposable
{
    private readonly TaskManagerDbContext _context;
    private readonly TaskService _taskService;

    public TaskServiceTests()
    {
        // Configurar base de datos en memoria para pruebas
        var options = new DbContextOptionsBuilder<TaskManagerDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new TaskManagerDbContext(options);
        _taskService = new TaskService(_context);

        // Seed data para pruebas
        SeedTestData();
    }

    private void SeedTestData()
    {
        var user = new User
        {
            Id = 1,
            FullName = "Test User",
            Email = "test@example.com",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var tasks = new List<TaskItem>
        {
            new TaskItem
            {
                Id = 1,
                Title = "Tarea de Prueba 1",
                Description = "Descripción de la tarea 1",
                Status = TaskManager.Domain.Enums.TaskStatus.Pending,
                Priority = TaskPriority.High,
                DueDate = DateTime.UtcNow.AddDays(7),
                AssignedUserId = 1,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new TaskItem
            {
                Id = 2,
                Title = "Tarea de Prueba 2",
                Description = "Descripción de la tarea 2",
                Status = TaskManager.Domain.Enums.TaskStatus.InProgress,
                Priority = TaskPriority.Medium,
                DueDate = DateTime.UtcNow.AddDays(3),
                AssignedUserId = 1,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new TaskItem
            {
                Id = 3,
                Title = "Tarea Completada",
                Description = "Tarea ya completada",
                Status = TaskManager.Domain.Enums.TaskStatus.Completed,
                Priority = TaskPriority.Low,
                DueDate = DateTime.UtcNow.AddDays(-1),
                AssignedUserId = 1,
                IsActive = true,
                CreatedAt = DateTime.UtcNow.AddDays(-5)
            }
        };

        _context.Users.Add(user);
        _context.Tasks.AddRange(tasks);
        _context.SaveChanges();
    }

    [Fact]
    public async Task GetAllTasksAsync_ShouldReturnAllActiveTasks()
    {
        // Act
        var result = await _taskService.GetAllTasksAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(3, result.Count());
        Assert.All(result, task => Assert.True(task.IsActive));
    }

    [Fact]
    public async Task GetTaskByIdAsync_WithValidId_ShouldReturnTask()
    {
        // Arrange
        var taskId = 1;

        // Act
        var result = await _taskService.GetTaskByIdAsync(taskId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(taskId, result.Id);
        Assert.Equal("Tarea de Prueba 1", result.Title);
    }

    [Fact]
    public async Task GetTaskByIdAsync_WithInvalidId_ShouldReturnNull()
    {
        // Arrange
        var invalidTaskId = 999;

        // Act
        var result = await _taskService.GetTaskByIdAsync(invalidTaskId);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task CreateTaskAsync_WithValidTask_ShouldCreateAndReturnTask()
    {
        // Arrange
        var newTask = new TaskItem
        {
            Title = "Nueva Tarea",
            Description = "Descripción de nueva tarea",
            Status = TaskManager.Domain.Enums.TaskStatus.Pending,
            Priority = TaskPriority.High,
            DueDate = DateTime.UtcNow.AddDays(5),
            AssignedUserId = 1,
            IsActive = true
        };

        // Act
        var result = await _taskService.CreateTaskAsync(newTask);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Id > 0);
        Assert.Equal("Nueva Tarea", result.Title);
        Assert.Equal(TaskManager.Domain.Enums.TaskStatus.Pending, result.Status);

        // Verificar que se guardó en la base de datos
        var savedTask = await _context.Tasks.FindAsync(result.Id);
        Assert.NotNull(savedTask);
        Assert.Equal("Nueva Tarea", savedTask.Title);
    }

    [Fact]
    public async Task UpdateTaskAsync_WithValidTask_ShouldUpdateAndReturnTask()
    {
        // Arrange
        var taskToUpdate = await _context.Tasks.FindAsync(1);
        Assert.NotNull(taskToUpdate);
        
        taskToUpdate.Title = "Título Actualizado";
        taskToUpdate.Status = TaskManager.Domain.Enums.TaskStatus.InProgress;

        // Act
        var result = await _taskService.UpdateTaskAsync(taskToUpdate);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Título Actualizado", result.Title);
        Assert.Equal(TaskManager.Domain.Enums.TaskStatus.InProgress, result.Status);

        // Verificar que se actualizó en la base de datos
        var updatedTask = await _context.Tasks.FindAsync(1);
        Assert.NotNull(updatedTask);
        Assert.Equal("Título Actualizado", updatedTask.Title);
    }

    [Fact]
    public async Task DeleteTaskAsync_WithValidId_ShouldMarkTaskAsInactive()
    {
        // Arrange
        var taskId = 1;

        // Act
        var result = await _taskService.DeleteTaskAsync(taskId);

        // Assert
        Assert.True(result);

        // Verificar que la tarea se marcó como inactiva
        var deletedTask = await _context.Tasks.FindAsync(taskId);
        Assert.NotNull(deletedTask);
        Assert.False(deletedTask.IsActive);
    }

    [Fact]
    public async Task DeleteTaskAsync_WithInvalidId_ShouldReturnFalse()
    {
        // Arrange
        var invalidTaskId = 999;

        // Act
        var result = await _taskService.DeleteTaskAsync(invalidTaskId);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task GetTasksByStatusAsync_ShouldReturnTasksWithSpecificStatus()
    {
        // Arrange
        var status = TaskManager.Domain.Enums.TaskStatus.Pending;

        // Act
        var result = await _taskService.GetTasksByStatusAsync(status);

        // Assert
        Assert.NotNull(result);
        Assert.Single(result);
        Assert.All(result, task => Assert.Equal(status, task.Status));
    }

    [Fact]
    public async Task SearchTasksAsync_ShouldReturnMatchingTasks()
    {
        // Arrange
        var searchTerm = "Tarea"; // Buscar por "Tarea" que está en los títulos de prueba

        // Act
        var result = await _taskService.SearchTasksAsync(searchTerm);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Any());
        Assert.All(result, task => 
            Assert.True(task.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                       task.Description.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)));
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}