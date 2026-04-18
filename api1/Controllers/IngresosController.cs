using Microsoft.AspNetCore.Mvc;
using api1.Data;

namespace api1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IngresosController : ControllerBase
    {
        private readonly IIngresoRepository _repo;
        public IngresosController(IIngresoRepository repo) { _repo = repo; }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _repo.GetAllAsync());

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Ingreso item)
        {
            await _repo.CreateAsync(item);
            return CreatedAtAction(nameof(Get), new { id = item.IdIngreso }, item);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, Ingreso item)
        {
            if (id != item.IdIngreso) return BadRequest();
            var updated = await _repo.UpdateAsync(item);
            if (updated == 0) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repo.DeleteAsync(id);
            if (deleted == 0) return NotFound();
            return NoContent();
        }
    }
}
