using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using FluentValidation;
using TaskFlow.Api.DTOs;
using TaskFlow.Api.Models;
using TaskFlow.Api.Services;

namespace TaskFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TaskController(ITaskService taskService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] bool? completed = null,
        [FromQuery] string? title = null)
    {
        var tasks = await taskService.GetAllAsync(
            completed, 
            title
            );
        
        return Ok(tasks);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var tasks = await taskService.GetByIdAsync(id);
        
        if (tasks is null) 
            return NotFound(new {message = $"Tarefa com ID {id} não encontrada."});
        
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
        catch(FluentValidation.ValidationException exception)
        {
            return BadRequest(new
            {
                errors = exception.Errors.Select(error => new
                {
                    field = error.PropertyName,
                    message = error.ErrorMessage
                })
            });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, TaskUpdateDto dto)
    {
        try
        {
            var taskUpdated = await taskService.UpdateAsync(id, dto);
            
            if (taskUpdated is null) 
                return NotFound(new {message = $"Tarefa com ID {id} não encontrada."});
            
            return Ok(taskUpdated);
        }
        catch (FluentValidation.ValidationException exception)
        {
            return BadRequest(new
            {
                errors = exception.Errors.Select(error => new
                {
                    field = error.PropertyName,
                    message = error.ErrorMessage
                })
            });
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