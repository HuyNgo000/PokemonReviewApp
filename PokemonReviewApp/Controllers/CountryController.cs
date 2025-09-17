using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using PokemonReviewApp.DTOs;
using PokemonReviewApp.Interfaces;
using PokemonReviewApp.Models;

namespace PokemonReviewApp.Controllers
{
    [Route("api/country")]
    [ApiController]
    public class CountryController : ControllerBase
    {
        private readonly ICountryRepository _countryRepository;
        private readonly IMapper _mapper;
        public CountryController(ICountryRepository countryRepository, IMapper mapper)
        {
            _countryRepository = countryRepository;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<IActionResult> GetCountries()
        {
            var countries = await _countryRepository.GetAllAsync();
            var countriesDto = _mapper.Map<List<CountryDto>>(countries);
            return Ok(countriesDto);
        }
        [HttpGet("{countryId}")]
        public async Task<IActionResult> GetCountry(int countryId)
        {
            if (!await _countryRepository.CountryExistsAsync(countryId))
                return NotFound();
            var country = await _countryRepository.GetByIdAsync(countryId);
            var countryDto = _mapper.Map<CountryDto>(country);
            return Ok(countryDto);
        }
        [HttpGet("owners/{ownerId}")]
        public async Task<IActionResult> GetCountryByOwner(int ownerId)
        {
            var country = await _countryRepository.GetByOwnerAsync(ownerId);
            if (country == null)
                return NotFound();
            var countryDto = _mapper.Map<CountryDto>(country);
            return Ok(countryDto);
        }
        [HttpGet("{countryId}/owners")]
        public async Task<IActionResult> GetOwnersFromACountry(int countryId)
        {
            if (!await _countryRepository.CountryExistsAsync(countryId))
                return NotFound();
            var owners = await _countryRepository.GetOwnersFromACountryAsync(countryId);
            var ownersDto = _mapper.Map<List<OwnerDto>>(owners);
            return Ok(ownersDto);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCountry([FromBody] CountryDto createDto)
        {
            if (createDto == null)
                return BadRequest(ModelState);
            var country = _mapper.Map<Country>(createDto);
            var createdCountry = await _countryRepository.CreateAsync(country);
            var countryDto = _mapper.Map<CountryDto>(createdCountry);
            return CreatedAtAction(nameof(GetCountry), new { countryId = countryDto.Id }, countryDto);
        }
        [HttpPut("{countryId}")]
        public async Task<IActionResult> UpdateCountry(int countryId, [FromBody] CountryDto updateDto)
        {
            if (updateDto == null)
                return BadRequest(ModelState);
            if (!await _countryRepository.CountryExistsAsync(countryId))
                return NotFound();
            var updatedCountry = await _countryRepository.UpdateAsync(countryId, updateDto);
            if (updatedCountry == null)
                return NotFound();
            var countryDto = _mapper.Map<CountryDto>(updatedCountry);
            return Ok(countryDto);
        }
        [HttpDelete("{countryId}")]
        public async Task<IActionResult> DeleteCountry(int countryId)
        {
            if (!await _countryRepository.CountryExistsAsync(countryId))
                return NotFound();
            var deletedCountry = await _countryRepository.DeleteAsync(countryId);
            if (deletedCountry == null)
                return NotFound();
            var countryDto = _mapper.Map<CountryDto>(deletedCountry);
            return Ok(countryDto);
        }
    }
}
