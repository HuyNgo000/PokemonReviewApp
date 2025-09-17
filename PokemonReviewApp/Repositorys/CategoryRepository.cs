using Microsoft.EntityFrameworkCore;
using PokemonReviewApp.Data;
using PokemonReviewApp.DTOs;
using PokemonReviewApp.Interfaces;
using PokemonReviewApp.Models;

namespace PokemonReviewApp.Repositorys
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDBContext _context;
        public CategoryRepository(ApplicationDBContext context) {
            _context = context;
        }
        public async Task<bool> CategoryExistsAsync(int categoryId)
        {
            return await _context.Categories.AnyAsync(c => c.Id == categoryId);
        }

        public async Task<Category> CreateAsync(Category category)
        {
            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();
            return category;
        }

        public async Task<Category> DeleteAsync(int cateId)
        {
            var existingCategory =  _context.Categories.FirstOrDefault(c => c.Id == cateId);
            if (existingCategory == null)
                return null;
            _context.Categories.Remove(existingCategory);
            await _context.SaveChangesAsync();
            return existingCategory;
        }

        public async Task<ICollection<Category>> GetAllAsync()
        {
            return await _context.Categories.ToListAsync();
        }

        public async Task<ICollection<Pokemon?>> GetByCategoryAsync(int categoryId)
        {
            return await _context.PokemonCategories.Where(pc => pc.CategoryId == categoryId)
                .Select(p => p.Pokemon).ToListAsync();
        }

        public Task<Category?> GetByIdAsync(int categoryId)
        {
            return _context.Categories.FirstOrDefaultAsync(c => c.Id == categoryId);
        }

        public async Task<Category> UpdateAsync(int cateId, CategoryDto updateDto)
        {
            var existingCategory =  _context.Categories.FirstOrDefault(c => c.Id == cateId);
            if (existingCategory == null)
                return null;
            existingCategory.Name = updateDto.Name;
            await _context.SaveChangesAsync();
            return existingCategory;
        }
    }
}
