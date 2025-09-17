using PokemonReviewApp.DTOs;
using PokemonReviewApp.Models;

namespace PokemonReviewApp.Interfaces
{
    public interface IReviewRepository
    {
        Task<ICollection<Review>> GetAllAsync();
        Task<Review> GetByIdAsync(int reviewId);
        Task<ICollection<Review>> GetReviewsByPokemonIdAsync(int pokeId);
        Task<Pokemon> GetPokemonByReviewIdAsync(int reviewId);
        Task<Reviewer> GetReviewerByReviewIdAsync(int reviewId);
        Task<ICollection<Review>> GetReviewsByReviewerIdAsync(int reviewerId);
        Task<Review> CreateAsync(int pokeId, int reviewerId, Review review);
        Task<Review> UpdateAsync(int reviewId, ReviewDto reviewDto);
        Task<Review> DeleteAsync(int reviewId);
        Task<List<Review>> DeleteListAsync(List<Review> reviews);
        Task<bool> ReviewExistsAsync(int reviewId);
    
    }
}
