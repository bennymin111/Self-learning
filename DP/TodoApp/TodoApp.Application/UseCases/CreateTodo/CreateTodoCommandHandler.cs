using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoApp.Application.Common;
using TodoApp.Application.DTOs;
using TodoApp.Domain.Entities;
using TodoApp.Domain.Repositories;

namespace TodoApp.Application.UseCases.CreateTodo
{
    public class CreateTodoCommandHandler
    {
        private readonly ITodoRepository _repository;

        public CreateTodoCommandHandler(ITodoRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<TodoItemDto>> Handle(CreateTodoCommand command)
        {
            var todoItem = TodoItem.Create(command.Title, command.Description);

            var created = await _repository.AddAsync(todoItem);

            var dto = new TodoItemDto
            {
                Id = created.Id,
                Title = created.Title,
                Description = created.Description,
                IsCompleted = created.IsCompleted,
                CreatedAt = created.CreatedAt,
                CompletedAt = created.CompletedAt
            };

            return Result<TodoItemDto>.Success(dto);
        }
    }
}
