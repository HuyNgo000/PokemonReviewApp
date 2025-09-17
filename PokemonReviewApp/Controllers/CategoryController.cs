using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using PokemonReviewApp.DTOs;
using PokemonReviewApp.Interfaces;
using PokemonReviewApp.Models;

namespace PokemonReviewApp.Controllers
{
    [Route("api/category")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryRepository _categoryRepo;
        private readonly IMapper _mapper;
        public CategoryController(ICategoryRepository categoryRepo, IMapper mapper)
        {
            _categoryRepo = categoryRepo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _categoryRepo.GetAllAsync();
            var categoriesDto = _mapper.Map<List<CategoryDto>>(categories);
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok(categoriesDto);
        }

        [HttpGet("{categoryId}")]
        public async Task<IActionResult> GetCategory([FromRoute] int categoryId)
        {
            if (!await _categoryRepo.CategoryExistsAsync(categoryId))
            {
                return NotFound();
            }
            var category = await _categoryRepo.GetByIdAsync(categoryId);
            var categoryDto = _mapper.Map<CategoryDto>(category);
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok(categoryDto);
        }

        [HttpGet("{categoryId}/pokemons")]
        public async Task<IActionResult> GetCategoryPokemons([FromRoute] int categoryId)
        {
            if (!await _categoryRepo.CategoryExistsAsync(categoryId))
            {
                return NotFound();
            }
            var pokemon = await _categoryRepo.GetByCategoryAsync(categoryId);
            var pokemonDto = _mapper.Map<List<PokemonDto>>(pokemon);
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok(pokemonDto);
        }
        [HttpPost]
        public async Task<IActionResult> CreateCategory([FromBody] CategoryDto categoryCreate)
        {
            if (categoryCreate == null)
            {
                return BadRequest(ModelState);
            }
            var category = _mapper.Map<Category>(categoryCreate);
            var createdCategory = await _categoryRepo.CreateAsync(category);
            var createdCategoryDto = _mapper.Map<CategoryDto>(createdCategory);
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return CreatedAtAction(nameof (GetCategories), new { categoryId = createdCategoryDto.Id }, createdCategoryDto);
        }

        [HttpPut("{categoryId}")]
        public async Task<IActionResult> UpdateCategory([FromRoute] int categoryId, [FromBody] CategoryDto updateDto)
        {
            if (updateDto == null)
            {
                return BadRequest(ModelState);
            }
            if (!await _categoryRepo.CategoryExistsAsync(categoryId))
            {
                return NotFound();
            }
            var updatedCategory = await _categoryRepo.UpdateAsync(categoryId, updateDto);
            if (updatedCategory == null)
            {
                return StatusCode(500, "Something went wrong while updating the category");
            }
            var updatedCategoryDto = _mapper.Map<CategoryDto>(updatedCategory);
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok(updatedCategoryDto);
        }

        [HttpDelete("{categoryId}")]
        public async Task<IActionResult> DeleteCategory([FromRoute] int categoryId)
        {
            if (!await _categoryRepo.CategoryExistsAsync(categoryId))
            {
                return NotFound();
            }
            var deletedCategory = await _categoryRepo.DeleteAsync(categoryId);
            if (deletedCategory == null)
            {
                return StatusCode(500, "Something went wrong while deleting the category");
            }
            var deletedCategoryDto = _mapper.Map<CategoryDto>(deletedCategory);
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok(deletedCategoryDto);
        }
    }
}
