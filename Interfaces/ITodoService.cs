using TodoApp.Api.DTOs.Todos;

namespace TodoApp.Api.Interfaces;

public interface ITodoService
{
    Task<List<TodoResponseDto>> GetAllByUserIdAsync(int userId);
    Task<TodoResponseDto?> GetByIdAsync(int userId, int todoId);
    Task<TodoResponseDto> CreateAsync(int userId, CreateTodoDto dto);
    Task<TodoResponseDto?> UpdateAsync(int userId, int todoId, UpdateTodoDto dto);
    Task<bool> DeleteAsync(int userId, int todoId);
}