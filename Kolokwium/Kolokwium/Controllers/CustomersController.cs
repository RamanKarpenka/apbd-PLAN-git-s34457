// KOPIOWAĆ — te same using-i zawsze potrzebne w kontrolerze
using Kolokwium.DTOs;
using Kolokwium.Exceptions;
using Kolokwium.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Kolokwium.Controllers
{
    [Route("api/[controller]")]
    // [controller] — automatycznie bierze nazwę klasy bez "Controller"
    // CustomersController → "customers" → pełna ścieżka: api/customers
    // ZMIENIĆ: jeśli w zadaniu ścieżka różni się od nazwy klasy — wpisz ją ręcznie
    // np. [Route("api/clients")] zamiast [controller]
    
    [ApiController] // KOPIOWAĆ DOSŁOWNIE
    public class CustomersController : ControllerBase // ZMIENIĆ: nazwę klasy według zadania
    {
        private readonly IDbService _dbService; // KOPIOWAĆ DOSŁOWNIE

        // KOPIOWAĆ DOSŁOWNIE — konstruktor zawsze taki sam
        public CustomersController(IDbService dbService)
        // ZMIENIĆ: nazwę klasy kontrolera
        {
            _dbService = dbService;
        }
        
        [Route("{id}/rentals")]
        // ZMIENIĆ: ścieżkę według zadania np. "{id}/orders"
        [HttpGet] // KOPIOWAĆ DOSŁOWNIE
        public async Task<IActionResult> GetById(int id) // ZMIENIĆ: nazwę metody i parametry
        {
            // KOPIOWAĆ STRUKTURĘ — try/catch zawsze taki sam dla GET
            try
            {
                var result = await _dbService.GetCustomerRentalsAsync(id);
                // ZMIENIĆ: nazwę metody serwisu
                return Ok(result);
            }
            catch (NotFoundException e)
            {
                return NotFound(e.Message); // 404 — zawsze NotFound dla NotFoundException
            }
        }
        
        [Route("{id}/rentals")]
        // ZMIENIĆ: ścieżkę według zadania — zazwyczaj taka sama jak GET
        [HttpPost] // KOPIOWAĆ DOSŁOWNIE
        public async Task<IActionResult> Post([FromRoute] int id, [FromBody] CreateRentalWithMoviesDto dto)
        // ZMIENIĆ: typ dto → nazwa DTO dla POST requestu
        // [FromRoute] — id bierzemy z URL
        // [FromBody] — dto bierzemy z ciała requestu (JSON)
        {
            // KOPIOWAĆ STRUKTURĘ — walidacja listy zawsze przed try/catch
            // ZMIENIĆ: dto.Movies → nazwa listy w twoim DTO
            if (!dto.Movies.Any())
            {
                return BadRequest("At least one item is required."); // 400
            }
            
            // KOPIOWAĆ STRUKTURĘ — try/catch zawsze taki sam dla POST
            try
            {
                await _dbService.CreateRentalWithMoviesAsync(id, dto);
                // ZMIENIĆ: nazwę metody serwisu i parametry
                
                return Created($"api/customers/{id}/rentals", dto);
                // 201 — zawsze Created dla POST
                // ZMIENIĆ: ścieżkę według zadania
            }
            catch (NotFoundException e)
            {
                return NotFound(e.Message); // 404
            }
        }
    }
}