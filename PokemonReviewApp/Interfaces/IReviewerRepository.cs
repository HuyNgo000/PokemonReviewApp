using PokemonReviewApp.Models;

namespace PokemonReviewApp.Interfaces
{
    public interface IReviewerRepository
    {
        Task<ICollection<Reviewer>> GetReviewersAsync();
        Task<Reviewer> GetReviewerAsync(int reviewerId);
        Task<ICollection<Review>> GetReviewsByReviewerAsync(int reviewerId);
        Task<Reviewer> CreateAsync(Reviewer reviewer);
        Task<Reviewer> UpdateAsync(int reviewerId, Reviewer reviewer);
        Task<Reviewer> DeleteAsync(int reviewerId);
        Task<bool> ReviewerExists(int reviewerId);
    }
}
