using Microsoft.AspNetCore.Mvc;
using RestauranteAPI.Repositories;

namespace RestauranteAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BebidaController : ControllerBase
    {

        private readonly IBebidaRepository _repository;

        public BebidaController(IBebidaRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<List<Bebida>>> GetBebidas()
        {
            var Bebidas = await _repository.GetAllAsync();
            return Ok(Bebidas);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Bebida>> GetBebida(int id)
        {
            var Bebida = await _repository.GetByIdAsync(id);
            if (Bebida == null)
            {
                return NotFound();
            }
            return Ok(Bebida);
        }

        [HttpPost]
        public async Task<ActionResult<Postre>> CreatePlato(Bebida bebida1)
        {
            await _repository.AddAsync(bebida1);
            return CreatedAtAction(nameof(GetBebida), new { id = bebida1.Id }, bebida1);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePlato(int id, Bebida updatedBebida)
        {
            var existingBebida = await _repository.GetByIdAsync(id);
            if (existingBebida == null)
            {
                return NotFound();
            }


            existingBebida.Nombre = updatedBebida.Nombre;
            existingBebida.Precio = updatedBebida.Precio;
            existingBebida.EsAlcoholica = updatedBebida.EsAlcoholica;

            await _repository.UpdateAsync(existingBebida);
            return NoContent();
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePlato(int id)
        {
            var bebida = await _repository.GetByIdAsync(id);
            if (bebida == null)
            {
                return NotFound();
            }
            await _repository.DeleteAsync(id);
            return NoContent();
        }


    }
}