using Microsoft.AspNetCore.Mvc;
using TaskFlow.Api.DTOs;
using TaskFlow.Api.Models;
using TaskFlow.Api.Services;

namespace TaskFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TaskController(ITaskService taskService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var tasks = await taskService.GetAllAsync();
        return Ok(tasks);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var tasks = await taskService.GetByIdAsync(id);
        return Ok(tasks);
    }

    [HttpPost]
    public async Task<IActionResult> Create(TaskCreateDto dto)
    {
        try
        {
            var createdTask = await taskService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = createdTask.Id }, createdTask);
        }
        catch(ArgumentException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, TaskUpdateDto dto)
    {
        try
        {
            var taskUpdated = await taskService.UpdateAsync(id, dto);
            return Ok(taskUpdated);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var sucess = await taskService.DeleteAsync(id);
        if (!sucess) return NotFound();
        
        return NoContent();
    }

    [HttpGet("Completed")]
    public async Task<IActionResult> GetCompleted()
    {
        var completedTask = await taskService.GetCompletedAsync();
        if (!completedTask.Any()) return NoContent();

        return Ok(completedTask);
    }
}