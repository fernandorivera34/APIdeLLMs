using Microsoft.AspNetCore.Mvc;
using FernandoRivera20251900154.Services.App;
using FernandoRivera20251900154.Models;

namespace FernandoRivera20251900154.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AiModelsController : ControllerBase
    {
        private readonly IAiModelAppService _service;

        public AiModelsController(IAiModelAppService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_service.GetAll());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            return Ok(_service.GetById(id));
        }

        [HttpPost]
        public IActionResult Create([FromBody] AiModel model)
        {
            var created = _service.Create(model);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] AiModel model)
        {
            return Ok(_service.Update(id, model));
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _service.Delete(id);
            return NoContent();
        }
    }
}
