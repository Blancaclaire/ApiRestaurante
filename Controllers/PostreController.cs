using Microsoft.AspNetCore.Mvc;
using RestauranteAPI.Repositories;
using RestauranteAPI.Services;

namespace RestauranteAPI.Controllers
{
   [Route("api/[controller]")]
   [ApiController]
   public class PostreController : ControllerBase
   {

    private readonly IPostreService _postreService;

    public PostreController(IPostreService postreService)
        {
            _postreService = postreService;
        }
    
        [HttpGet]
        public async Task<ActionResult<List<Postre>>> GetPostres()
        {
            var postres = await _postreService.GetAllAsync();
            return Ok(postres);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Postre>> GetPostre(int id)
        {
            var postre = await _postreService.GetByIdAsync(id);
            if (postre == null)
            {
                return NotFound();
            }
            return Ok(postre);
        }

        [HttpPost]
        public async Task<ActionResult<Postre>> CreatePlato(Postre postre)
        {
            await _postreService.AddAsync(postre);
            return CreatedAtAction(nameof(GetPostre), new { id = postre.Id }, postre);
        }

       [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePlato(int id, Postre updatedPlato)
        {
            var existingPostre = await _postreService.GetByIdAsync(id);
            if (existingPostre == null)
            {
                return NotFound();
            }

        
            existingPostre.Nombre = updatedPlato.Nombre;
            existingPostre.Precio = updatedPlato.Precio;
            existingPostre.Calorias = updatedPlato.Calorias;

            await _postreService.UpdateAsync(existingPostre);
            return NoContent();
        }

  
       [HttpDelete("{id}")]
       public async Task<IActionResult> DeletePlato(int id)
       {
           var postre = await _postreService.GetByIdAsync(id);
           if (postre == null)
           {
               return NotFound();
           }
           await _postreService.DeleteAsync(id);
           return NoContent();
       }

    
   }
}