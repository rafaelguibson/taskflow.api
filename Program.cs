using Microsoft.EntityFrameworkCore;
using FluentValidation;
using TaskFlow.Api.Validators;
using TaskFlow.Api.Data;
using TaskFlow.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddDbContext<AppDbContext>(options => 
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
// Added dependency injection for Task Service
builder.Services.AddScoped<ITaskService, TaskService>();

// Adding Validator to program build
builder.Services.AddValidatorsFromAssemblyContaining<TaskCreateDtoValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<TaskUpdateDtoValidator>();

builder.Services.AddOpenApi();
// Configurar Swagger / OpenAPI (se aplicável)
builder.Services.AddEndpointsApiExplorer();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
