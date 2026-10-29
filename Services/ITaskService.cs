using TaskFlow.Api.DTOs;
using TaskFlow.Api.Models;

namespace TaskFlow.Api.Services;

public interface ITaskService
{
    Task<List<TaskResponseDto>> GetAllAsync(
        bool? completed,
        string? title
        );
    Task<TaskResponseDto?> GetByIdAsync(int id);
    Task<TaskResponseDto> CreateAsync(TaskCreateDto dto);
    Task<TaskResponseDto?> UpdateAsync(int id, TaskUpdateDto dto);
    Task<bool> DeleteAsync(int id);
    Task<List<TaskResponseDto>> GetCompletedAsync();
}