using Microsoft.AspNetCore.Mvc;
using Electiva2v1.Models;
using Electiva2v1.Services;

namespace Electiva2v1.Controllers
{
    [ApiController]
    [Route("api/tareas")]
    public class TasksController : ControllerBase
    {
        private readonly TaskService _service;

        public TasksController(TaskService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var tasks = _service.GetAll();
            return Ok(tasks);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var task = _service.GetById(id);
            if (task == null) return NotFound();
            return Ok(task);
        }

        [HttpPost]
        public IActionResult Create([FromBody] TaskModel model)
        {
            if (model == null || string.IsNullOrWhiteSpace(model.Title))
                return BadRequest();

            var created = _service.Add(new TaskModel { Title = model.Title, Description = model.Description, IsCompleted = model.IsCompleted });
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] TaskModel model)
        {
            if (model == null || string.IsNullOrWhiteSpace(model.Title))
                return BadRequest();

            var updated = new TaskModel { Title = model.Title, Description = model.Description, IsCompleted = model.IsCompleted };
            var result = _service.Update(id, updated);
            if (!result) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var result = _service.Delete(id);
            if (!result) return NotFound();
            return NoContent();
        }

        [HttpPatch("{id}/completar")]
        public IActionResult MarkCompleted(int id)
        {
            var result = _service.MarkCompleted(id);
            if (!result) return NotFound();
            return NoContent();
        }
    }
}
