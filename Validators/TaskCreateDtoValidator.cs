using FluentValidation;
using TaskFlow.Api.DTOs;

namespace TaskFlow.Api.Validators;

public class TaskCreateDtoValidator : AbstractValidator<TaskCreateDto>
{
    public TaskCreateDtoValidator()
    {
        RuleFor(dto => dto.Title)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("O Título da tarefa é obrigatorio.")
            .MinimumLength(3)
            .WithMessage("O título deve possuir pelo menos 3 caracteres.")
            .MaximumLength(100)
            .WithMessage("O título deve possuir no máximo 100 caracteres.");
        
        RuleFor(dto => dto.Description)
            .MaximumLength(500)
            .WithMessage("A descrição deve ter no máximo 500 caracteres.");
    }
}