using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoApp.Api.DTOs.Todos;
using TodoApp.Api.Interfaces;

namespace TodoApp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TodosController : ControllerBase
{
    private readonly ITodoService _todoService;

    public TodosController(ITodoService todoService)
    {
        _todoService = todoService;
    }

    [HttpGet]
    public async Task<ActionResult<List<TodoResponseDto>>> GetAll()
    {
        var userId = GetUserId();
        var todos = await _todoService.GetAllByUserIdAsync(userId);
        return Ok(todos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TodoResponseDto>> GetById(int id)
    {
        var userId = GetUserId();
        var todo = await _todoService.GetByIdAsync(userId, id);

        if (todo is null)
            return NotFound(new { message = "Задача не найдена." });

        return Ok(todo);
    }

    [HttpPost]
    public async Task<ActionResult<TodoResponseDto>> Create(CreateTodoDto dto)
    {
        var userId = GetUserId();
        var createdTodo = await _todoService.CreateAsync(userId, dto);

        return CreatedAtAction(nameof(GetById), new { id = createdTodo.Id }, createdTodo);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<TodoResponseDto>> Update(int id, UpdateTodoDto dto)
    {
        var userId = GetUserId();
        var updatedTodo = await _todoService.UpdateAsync(userId, id, dto);

        if (updatedTodo is null)
            return NotFound(new { message = "Задача не найдена." });

        return Ok(updatedTodo);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = GetUserId();
        var deleted = await _todoService.DeleteAsync(userId, id);

        if (!deleted)
            return NotFound(new { message = "Задача не найдена." });

        return NoContent();
    }

    private int GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrWhiteSpace(userIdClaim))
            throw new UnauthorizedAccessException("Пользователь не авторизован.");

        return int.Parse(userIdClaim);
    }
}