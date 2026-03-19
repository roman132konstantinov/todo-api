using Microsoft.EntityFrameworkCore;
using TodoApp.Api.Data;
using TodoApp.Api.DTOs.Todos;
using TodoApp.Api.Interfaces;
using TodoApp.Api.Models;

namespace TodoApp.Api.Services;

public class TodoService : ITodoService
{
    private readonly AppDbContext _db;

    public TodoService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<TodoResponseDto>> GetAllByUserIdAsync(int userId)
    {
        return await _db.Todos
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new TodoResponseDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                IsCompleted = t.IsCompleted,
                CreatedAt = t.CreatedAt,
                DueDate = t.DueDate
            })
            .ToListAsync();
    }

    public async Task<TodoResponseDto?> GetByIdAsync(int userId, int todoId)
    {
        return await _db.Todos
            .Where(t => t.UserId == userId && t.Id == todoId)
            .Select(t => new TodoResponseDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                IsCompleted = t.IsCompleted,
                CreatedAt = t.CreatedAt,
                DueDate = t.DueDate
            })
            .FirstOrDefaultAsync();
    }

    public async Task<TodoResponseDto> CreateAsync(int userId, CreateTodoDto dto)
    {
        var todo = new TodoItem
        {
            Title = dto.Title,
            Description = dto.Description,
            DueDate = dto.DueDate,
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow,
            UserId = userId
        };

        _db.Todos.Add(todo);
        await _db.SaveChangesAsync();

        return new TodoResponseDto
        {
            Id = todo.Id,
            Title = todo.Title,
            Description = todo.Description,
            IsCompleted = todo.IsCompleted,
            CreatedAt = todo.CreatedAt,
            DueDate = todo.DueDate
        };
    }

    public async Task<TodoResponseDto?> UpdateAsync(int userId, int todoId, UpdateTodoDto dto)
    {
        var todo = await _db.Todos.FirstOrDefaultAsync(t => t.UserId == userId && t.Id == todoId);

        if (todo is null)
            return null;

        todo.Title = dto.Title;
        todo.Description = dto.Description;
        todo.IsCompleted = dto.IsCompleted;
        todo.DueDate = dto.DueDate;

        await _db.SaveChangesAsync();

        return new TodoResponseDto
        {
            Id = todo.Id,
            Title = todo.Title,
            Description = todo.Description,
            IsCompleted = todo.IsCompleted,
            CreatedAt = todo.CreatedAt,
            DueDate = todo.DueDate
        };
    }

    public async Task<bool> DeleteAsync(int userId, int todoId)
    {
        var todo = await _db.Todos.FirstOrDefaultAsync(t => t.UserId == userId && t.Id == todoId);

        if (todo is null)
            return false;

        _db.Todos.Remove(todo);
        await _db.SaveChangesAsync();

        return true;
    }
}