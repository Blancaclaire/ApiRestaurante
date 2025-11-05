using Microsoft.AspNetCore.Mvc;
using RestauranteAPI.Repositories;

namespace RestauranteAPI.Controllers
{
   [Route("api/[controller]")]
   [ApiController]
   public class ComboController : ControllerBase
    {


        private readonly IComboRepository _comboRepository;
      
    public ComboController(IComboRepository  comboRepository )
        {
            _comboRepository = comboRepository;
    
        }

        [HttpGet]
        public async Task<ActionResult<List<Combo>>> GetCombos()
        {
            var combos = await _comboRepository.GetAllAsync();
            return Ok(combos);
        }
        
        /*
        [HttpGet("{id}")]
        public async Task<ActionResult<Postre>> GetPostre(int id)
        {
            var postre = await _repository.GetByIdAsync(id);
            if (postre == null)
            {
                return NotFound();
            }
            return Ok(postre);
        }

        [HttpPost]
        public async Task<ActionResult<Postre>> CreatePlato(Postre plato)
        {
            await _repository.AddAsync(plato);
            return CreatedAtAction(nameof(GetPostre), new { id = plato.Id }, plato);
        }

       [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePlato(int id, Postre updatedPlato)
        {
            var existingPostre = await _repository.GetByIdAsync(id);
            if (existingPostre == null)
            {
                return NotFound();
            }

        
            existingPostre.Nombre = updatedPlato.Nombre;
            existingPostre.Precio = updatedPlato.Precio;
            existingPostre.Calorias = updatedPlato.Calorias;

            await _repository.UpdateAsync(existingPostre);
            return NoContent();
        }

  
       [HttpDelete("{id}")]
       public async Task<IActionResult> DeletePlato(int id)
       {
           var plato = await _repository.GetByIdAsync(id);
           if (plato == null)
           {
               return NotFound();
           }
           await _repository.DeleteAsync(id);
           return NoContent();
       }

    */

   }
}