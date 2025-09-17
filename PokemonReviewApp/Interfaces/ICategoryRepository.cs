using PokemonReviewApp.DTOs;
using PokemonReviewApp.Models;

namespace PokemonReviewApp.Interfaces
{
    public interface ICategoryRepository
    {
        Task<ICollection<Category>> GetAllAsync();
        Task<Category?> GetByIdAsync(int categoryId);
        Task<bool> CategoryExistsAsync(int categoryId);
        Task<ICollection<Pokemon?>> GetByCategoryAsync(int categoryId);
        Task<Category> CreateAsync(Category category);
        Task<Category> UpdateAsync(int cateId, CategoryDto updateDto);
        Task<Category> DeleteAsync(int cateId);
    }
}
