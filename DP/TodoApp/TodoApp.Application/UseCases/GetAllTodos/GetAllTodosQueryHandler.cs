using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoApp.Application.Common;
using TodoApp.Application.DTOs;
using TodoApp.Domain.Repositories;

namespace TodoApp.Application.UseCases.GetAllTodos
{
    public class GetAllTodosQueryHandler
    {
        private readonly ITodoRepository _repository;

        public GetAllTodosQueryHandler(ITodoRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<IEnumerable<TodoItemDto>>> Handle(GetAllTodosQuery query)
        {
            var todos = await _repository.GetAllAsync();

            var dtos = todos.Select(todo => new TodoItemDto
            {
                Id = todo.Id,
                Title = todo.Title,
                Description = todo.Description,
                IsCompleted = todo.IsCompleted,
                CreatedAt = todo.CreatedAt,
                CompletedAt = todo.CompletedAt
            });

            return Result<IEnumerable<TodoItemDto>>.Success(dtos);
        }
    }

}
