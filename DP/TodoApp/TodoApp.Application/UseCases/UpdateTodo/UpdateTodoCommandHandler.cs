using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoApp.Application.Common;
using TodoApp.Application.DTOs;
using TodoApp.Domain.Repositories;

namespace TodoApp.Application.UseCases.UpdateTodo
{
    public class UpdateTodoCommandHandler
    {
        private readonly ITodoRepository _repository;

        public UpdateTodoCommandHandler(ITodoRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<TodoItemDto>> Handle(UpdateTodoCommand command)
        {
            var todo = await _repository.GetByIdAsync(command.Id);

            if (todo == null)
                return Result<TodoItemDto>.Failure($"Todo with ID {command.Id} not found");

            todo.UpdateDetails(command.Title, command.Description);

            if (command.IsCompleted && !todo.IsCompleted)
                todo.MarkAsCompleted();
            else if (!command.IsCompleted && todo.IsCompleted)
                todo.MarkAsIncomplete();

            await _repository.UpdateAsync(todo);

            var dto = new TodoItemDto
            {
                Id = todo.Id,
                Title = todo.Title,
                Description = todo.Description,
                IsCompleted = todo.IsCompleted,
                CreatedAt = todo.CreatedAt,
                CompletedAt = todo.CompletedAt
            };

            return Result<TodoItemDto>.Success(dto);
        }
    }
}
