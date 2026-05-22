using Microsoft.AspNetCore.Mvc;
using Todo.Application.Services;
using TodoModel = Todo.Infrastructure.Todo;

namespace Todo.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoController : ControllerBase
    {
        private readonly ITodoService _service;

        public TodoController(ITodoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAll());
        }

        [HttpPost]
        public IActionResult Create(TodoModel todo)
        {
            return Ok();
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, TodoModel todo)
        {
            return Ok();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            return Ok();
        }
    }
}