using FluentValidation;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.Data;
using TaskFlow.Api.DTOs;
using TaskFlow.Api.Models;

namespace TaskFlow.Api.Services;

public class TaskService(
        AppDbContext context,
        IValidator<TaskCreateDto> createValidator
        ) : ITaskService
{
        private readonly AppDbContext _context = context;
        
        private readonly IValidator<TaskCreateDto> _createValidator = createValidator;

        public async Task<List<TaskResponseDto>> GetAllAsync(
                bool? completed,
                string? title
        )
        {
                IQueryable<TaskItem> query = _context.Tasks.AsNoTracking();

                if (completed.HasValue)
                {
                        query = query.Where(task =>
                                task.Completed == completed.Value
                        );
                }

                if (!string.IsNullOrWhiteSpace(title))
                {
                        string normalizedTitle = title.Trim();

                        query = query.Where(task =>
                                EF.Functions.ILike(
                                        task.Title,
                                        $"%{normalizedTitle}%"
                                )
                        );
                }

                return await query
                        .Select(task => new TaskResponseDto
                        {
                                Id = task.Id,
                                Title = task.Title,
                                Description = task.Description,
                                Completed = task.Completed
                        })
                        .ToListAsync();
        }

        public async Task<TaskResponseDto?> GetByIdAsync(int id)
        {
                var task = await _context.Tasks.FindAsync(id);
                return task == null ? null : MapToResponse(task);
        }

        public async Task<TaskResponseDto> CreateAsync(TaskCreateDto dto)
        {
                await _createValidator.ValidateAndThrowAsync(dto);

                var task = new TaskItem
                {
                        Title = dto.Title.Trim(),
                        Description = dto.Description?.Trim(),
                        Completed = false
                };
                _context.Tasks.Add(task);
                await _context.SaveChangesAsync();

                return MapToResponse(task);

        }

        public async Task<TaskResponseDto?> UpdateAsync(int id, TaskUpdateDto dto)
        {
                var existingTask = await _context.Tasks.FindAsync(id);
                if (existingTask == null) return null;
                
                ValidateTitle(dto.Title);

                existingTask.Title = dto.Title;
                existingTask.Description = dto.Description;
                existingTask.Completed = dto.Completed;

                await _context.SaveChangesAsync();
                return MapToResponse(existingTask);
        }

        public async Task<bool> DeleteAsync(int id)
        {
                var taskToDelete = await _context.Tasks.FindAsync(id);
                if (taskToDelete == null) return false;

                _context.Tasks.Remove(taskToDelete);
                await _context.SaveChangesAsync();
                return true;
        }

        public async Task<List<TaskResponseDto>> GetCompletedAsync()
        {
                var completedTasks = await _context.Tasks
                        .Where(t => t.Completed)
                        .ToListAsync();

                return completedTasks.Select(MapToResponse).ToList();
        }
        private static TaskResponseDto MapToResponse(TaskItem task)
        {
                return new TaskResponseDto
                {
                        Id = task.Id,
                        Title = task.Title,
                        Description = task.Description,
                        Completed = task.Completed
                };
        }

        private static void ValidateTitle(string title)
        {
                if (string.IsNullOrWhiteSpace(title))
                        throw new ArgumentException("O titulo da tarefa não pode ser vazio.");
                if (title.Length < 3)
                        throw new ArgumentException("O título da tarefa deve ter pelo menos 3 caracteres.");
        }
}