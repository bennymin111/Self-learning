using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoApp.Application.Common;
using TodoApp.Domain.Repositories;

namespace TodoApp.Application.UseCases.DeleteTodo
{
    public class DeleteTodoCommandHandler
    {
        private readonly ITodoRepository _repository;

        public DeleteTodoCommandHandler(ITodoRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result> Handle(DeleteTodoCommand command)
        {
            var todo = await _repository.GetByIdAsync(command.Id);

            if (todo == null)
                return Result.Failure($"Todo with ID {command.Id} not found");

            await _repository.DeleteAsync(todo);

            return Result.Success();
        }
    }
}
