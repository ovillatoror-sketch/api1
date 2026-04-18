using Microsoft.AspNetCore.Mvc;
using api1.Data;

namespace api1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlanillaController : ControllerBase
    {
        private readonly IPlanillaRepository _repo;
        public PlanillaController(IPlanillaRepository repo) { _repo = repo; }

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
        public async Task<IActionResult> Create(Planilla item)
        {
            await _repo.CreateAsync(item);
            return CreatedAtAction(nameof(Get), new { id = item.IdPlanilla }, item);
        }

        [HttpPost("crearPlanilla")]
        public async Task<IActionResult> CrearPlanilla([FromBody] Planilla request)
        {
            var id = await _repo.CrearPlanillaSPAsync(request.Fecha);
            if (id == 0) return BadRequest("No se pudo crear la planilla");
            return CreatedAtAction(nameof(Get), new { id }, new { IdPlanilla = id, Fecha = request.Fecha });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, Planilla item)
        {
            if (id != item.IdPlanilla) return BadRequest();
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
