using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using PokemonReviewApp.DTOs;
using PokemonReviewApp.Interfaces;
using PokemonReviewApp.Models;

namespace PokemonReviewApp.Controllers
{
    [Route("api/owner")]
    [ApiController]
    public class OwnerController : ControllerBase
    {
        private readonly IOwnerRepository _ownerRepository;
        private readonly IMapper _mapper;
        public OwnerController(IOwnerRepository ownerRepository, IMapper mapper)
        {
            _ownerRepository = ownerRepository;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<IActionResult> GetOwners()
        {
            var owners = await _ownerRepository.GetAllAsync();
            return Ok(_mapper.Map<ICollection<OwnerDto>>(owners));
        }
        [HttpGet("{ownerId}")]
        public async Task<IActionResult> GetOwner(int ownerId)
        {
            if (!await _ownerRepository.OwnerExistsAsync(ownerId))
                return NotFound();
            var owner = await _ownerRepository.GetByIdAsync(ownerId);
            return Ok(_mapper.Map<OwnerDto>(owner));
        }
        [HttpGet("{ownerId}/pokemon")]
        public async Task<IActionResult> GetPokemonByOwner(int ownerId)
        {
            if (!await _ownerRepository.OwnerExistsAsync(ownerId))
                return NotFound();
            var pokemons = await _ownerRepository.GetByOwnerIdAsync(ownerId);
            return Ok(_mapper.Map<List<PokemonDto>>(pokemons));
        }
        [HttpPost]
        public async Task<IActionResult> CreateOwner([FromQuery] int countryId, [FromBody] OwnerDto ownerCreate)
        {
            if (ownerCreate == null)
                return BadRequest(ModelState);
            var owner = _mapper.Map<Owner>(ownerCreate);
            var createdOwner = await _ownerRepository.CreateAsync(countryId, owner);
            return Ok(_mapper.Map<OwnerDto>(createdOwner));
        }

        [HttpPut("{ownerId}")]
        public async Task<IActionResult> UpdateOwner(int ownerId, [FromQuery] int countryId, [FromBody] OwnerDto ownerUpdate)
        {
            if (ownerUpdate == null)
                return BadRequest(ModelState);
            if (!await _ownerRepository.OwnerExistsAsync(ownerId))
                return NotFound();
            var updatedOwner = await _ownerRepository.UpdateAsync(ownerId, countryId, ownerUpdate);
            return Ok(_mapper.Map<OwnerDto>(updatedOwner));
        }
        [HttpDelete("{ownerId}")]
        public async Task<IActionResult> DeleteOwner(int ownerId)
        {
            if (!await _ownerRepository.OwnerExistsAsync(ownerId))
                return NotFound();
            var deletedOwner = await _ownerRepository.DeleteAsync(ownerId);
            return Ok(_mapper.Map<OwnerDto>(deletedOwner));
        }
    }
}
