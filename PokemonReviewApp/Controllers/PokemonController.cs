using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using PokemonReviewApp.DTOs;
using PokemonReviewApp.Interfaces;
using PokemonReviewApp.Models;

namespace PokemonReviewApp.Controllers
{
    [Route("api/pokemon")]
    [ApiController]
    public class PokemonController : Controller
    {
        private readonly IPokemonRepository _pokemonRepo;
        private readonly IMapper _mapper;
        private readonly IReviewRepository _reviewRepo;
        public PokemonController(IPokemonRepository pokemonRepo, IMapper mapper,IReviewRepository reviewRepo)
        {
            _pokemonRepo = pokemonRepo;
            _mapper = mapper;
            _reviewRepo = reviewRepo;
        }
        [HttpGet]
        public async Task<IActionResult> GetPokemons()
        {
            var pokemons = await _pokemonRepo.GetPokemonsAsync();
            var pokemonsDto = _mapper.Map<List<PokemonDto>>(pokemons);
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok(pokemonsDto);
        }

        [HttpGet("{pokeId}")]
        public async Task<IActionResult> getPokemonId([FromRoute] int pokeId)
        {
            if (!await _pokemonRepo.PokemonExistsAsync(pokeId))
            {
                return NotFound();
            }
            var pokemon = await _pokemonRepo.GetPokemonByIdAsync(pokeId);
            var pokemonDto = _mapper.Map<PokemonDto>(pokemon);
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok(pokemonDto);
        }

        [HttpGet("name")]
        public async Task<IActionResult> getPokemonByName(string name)
        {
            var pokemon = await _pokemonRepo.GetNameAsync(name);
            var pokemonDto = _mapper.Map<PokemonDto>(pokemon);
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok(pokemonDto);
        }
        [HttpGet("rating/{pokeId}")]
        public async Task<IActionResult> getPokemonRating([FromRoute] int pokeId)
        {
            if (!await _pokemonRepo.PokemonExistsAsync(pokeId))
            {
                return NotFound();
            }
            var rating = await _pokemonRepo.GetPokemonRating(pokeId);
            
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok(rating);
        }

        [HttpGet("{pokeId}/owners")]
        public async Task<IActionResult> getOwnersByPokemon([FromRoute] int pokeId)
        {
            if (!await _pokemonRepo.PokemonExistsAsync(pokeId))
            {
                return NotFound();
            }
            var owners = await _pokemonRepo.GetOwnerByPokemonIdAsync(pokeId);
            var ownersDto = _mapper.Map<List<OwnerDto>>(owners);
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok(ownersDto);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePokemon([FromQuery] int ownerId,[FromQuery] int categoryId, [FromBody] PokemonDto pokemonCreate)
        {
            if (pokemonCreate == null)
                return BadRequest("Pokemon data is required.");

            // Check trùng tên
            if (await _pokemonRepo.PokemonExistsAsync(pokemonCreate.Name))
            {
                ModelState.AddModelError("", "Pokemon already exists");
                return StatusCode(422, ModelState);
            }

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Map sang entity
            var pokemon = _mapper.Map<Pokemon>(pokemonCreate);

            var createdPokemon = await _pokemonRepo.CreateAsync(ownerId, categoryId, pokemon);

            var pokemonDto = _mapper.Map<PokemonDto>(createdPokemon);

            return CreatedAtAction(nameof(getPokemonId),
                new { pokeId = pokemonDto.Id },
                pokemonDto);
        }

        [HttpPut("{pokeId}")]
        public async Task<IActionResult> UpdatePokemon(int pokeId, [FromQuery] int ownerId, [FromQuery] int categoryId, [FromBody] PokemonDto pokemonUpdate)
        {
            if (pokemonUpdate == null)
                return BadRequest("Pokemon data is required.");

            if (!await _pokemonRepo.PokemonExistsAsync(pokeId))
                return NotFound("Pokemon not found.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Map DTO sang entity
            var pokemon = _mapper.Map<Pokemon>(pokemonUpdate);

            var updatedPokemon = await _pokemonRepo.UpdateAsync(pokeId, ownerId, categoryId, pokemon);

            if (updatedPokemon == null)
                return NotFound("Pokemon not found.");

            var pokemonDto = _mapper.Map<PokemonDto>(updatedPokemon);

            return Ok(pokemonDto);
        }
        [HttpDelete("{pokeId}")]
        public async Task<IActionResult> DeletePokemon([FromRoute] int pokeId)
        {
            if (!await _pokemonRepo.PokemonExistsAsync(pokeId))
            {
                return NotFound();
            }
            var deleteReviews = await _reviewRepo.GetReviewsByPokemonIdAsync(pokeId);
            
            if(!ModelState.IsValid) 
                return BadRequest(ModelState);

            await _reviewRepo.DeleteListAsync(deleteReviews.ToList());
            var deletedPokemon = await _pokemonRepo.DeleteAsync(pokeId);

            var pokemonDto = _mapper.Map<PokemonDto>(deletedPokemon);
            return Ok(pokemonDto);
        }

    }
}
