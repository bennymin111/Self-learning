using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoApp.Application.Common;
using TodoApp.Application.DTOs;
using TodoApp.Domain.Repositories;

namespace TodoApp.Application.UseCases.GetTodo
{
    public class GetTodoQueryHandler
    {
        private readonly ITodoRepository _repository;

        public GetTodoQueryHandler(ITodoRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<TodoItemDto>> Handle(GetTodoQuery query)
        {
            var todo = await _repository.GetByIdAsync(query.Id);

            if (todo == null)
                return Result<TodoItemDto>.Failure($"Todo with ID {query.Id} not found");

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
