using Microsoft.AspNetCore.Mvc;
using System;
using WebScraping_Pokemon.Models;
using WebScraping_Pokemon.Services;

namespace WebScraping_Pokemon.Controllers
{
    [Route("api/Pokemones")]
    [ApiController]
    public class PokemonController : Controller
    {
        public readonly ScrapingService _scrapingService;
        public PokemonController()
        {
            _scrapingService =new ScrapingService();
        }
        [HttpGet]
        public async Task<ActionResult<List<Pokemon>>> ObtenerPokemones()
        {
            try
            {
                var pokemones = await _scrapingService.ObtenerPokemones();
                return Ok(pokemones);
            }
            catch (Exception ex)
            {

                return StatusCode(500, $"Error al procesar: {ex.Message}");
            }
        }
    }
}
