using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using TodoApp.Application.UseCases.CreateTodo;
using TodoApp.Application.UseCases.DeleteTodo;
using TodoApp.Application.UseCases.GetAllTodos;
using TodoApp.Application.UseCases.GetTodo;
using TodoApp.Application.UseCases.UpdateTodo;

namespace TodoApp.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodosController : ControllerBase
    {
        private readonly CreateTodoCommandHandler _createHandler;
        private readonly UpdateTodoCommandHandler _updateHandler;
        private readonly DeleteTodoCommandHandler _deleteHandler;
        private readonly GetTodoQueryHandler _getHandler;
        private readonly GetAllTodosQueryHandler _getAllHandler;
        private readonly IValidator<CreateTodoCommand> _createValidator;
        private readonly IValidator<UpdateTodoCommand> _updateValidator;

        public TodosController(
            CreateTodoCommandHandler createHandler,
            UpdateTodoCommandHandler updateHandler,
            DeleteTodoCommandHandler deleteHandler,
            GetTodoQueryHandler getHandler,
            GetAllTodosQueryHandler getAllHandler,
            IValidator<CreateTodoCommand> createValidator,
            IValidator<UpdateTodoCommand> updateValidator)
        {
            _createHandler = createHandler;
            _updateHandler = updateHandler;
            _deleteHandler = deleteHandler;
            _getHandler = getHandler;
            _getAllHandler = getAllHandler;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _getAllHandler.Handle(new GetAllTodosQuery());
            return Ok(result.Value);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _getHandler.Handle(new GetTodoQuery { Id = id });

            if (result.IsFailure)
                return NotFound(new { error = result.Error });

            return Ok(result.Value);
        }

  
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTodoCommand command)
        {
            var validationResult = await _createValidator.ValidateAsync(command);
            if (!validationResult.IsValid)
                return BadRequest(new
                {
                    errors = validationResult.Errors.Select(e => new
                    {
                        field = e.PropertyName,
                        message = e.ErrorMessage
                    })
                });

            var result = await _createHandler.Handle(command);

            if (result.IsFailure)
                return BadRequest(new { error = result.Error });

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Value!.Id },
                result.Value);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTodoCommand command)
        {
            command.Id = id;

            var validationResult = await _updateValidator.ValidateAsync(command);
            if (!validationResult.IsValid)
                return BadRequest(new
                {
                    errors = validationResult.Errors.Select(e => new
                    {
                        field = e.PropertyName,
                        message = e.ErrorMessage
                    })
                });

            var result = await _updateHandler.Handle(command);

            if (result.IsFailure)
                return NotFound(new { error = result.Error });

            return Ok(result.Value);
        }

        
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _deleteHandler.Handle(new DeleteTodoCommand { Id = id });

            if (result.IsFailure)
                return NotFound(new { error = result.Error });

            return NoContent();
        }
    }
}
