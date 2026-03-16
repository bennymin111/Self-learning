using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoApp.Application.UseCases.CreateTodo
{
    public class CreateTodoCommand
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
