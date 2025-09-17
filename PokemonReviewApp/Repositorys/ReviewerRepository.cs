using Microsoft.EntityFrameworkCore;
using PokemonReviewApp.Data;
using PokemonReviewApp.Interfaces;
using PokemonReviewApp.Models;
using System.Threading.Tasks;

namespace PokemonReviewApp.Repositorys
{
    public class ReviewerRepository : IReviewerRepository
    {
        private readonly ApplicationDBContext _context;
        public ReviewerRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<Reviewer> CreateAsync(Reviewer reviewer)
        {
            await _context.Reviewers.AddAsync(reviewer);
            await _context.SaveChangesAsync();
            return reviewer;
        }

        public async Task<Reviewer> DeleteAsync(int reviewerId)
        {
            var existingReviewer = _context.Reviewers.FirstOrDefault(r => r.Id == reviewerId);
            if (existingReviewer == null)
                return null;
            _context.Reviewers.Remove(existingReviewer);
            await _context.SaveChangesAsync();
            return existingReviewer;
        }

        public async Task<Reviewer> GetReviewerAsync(int reviewerId)
        {
            return await _context.Reviewers.FirstOrDefaultAsync(r => r.Id == reviewerId);
        }

        public async Task<ICollection<Reviewer>> GetReviewersAsync()
        {
            return await _context.Reviewers.ToListAsync();
        }

        public async Task<ICollection<Review>> GetReviewsByReviewerAsync(int reviewerId)
        {
            return await _context.Reviews
                .Where(r => r.Reviewer.Id == reviewerId)
                .ToListAsync();
        }

        public async Task<bool> ReviewerExists(int reviewerId)
        {
            return await _context.Reviewers.AnyAsync(r => r.Id == reviewerId);
        }

        public async Task<Reviewer> UpdateAsync(int reviewerId, Reviewer reviewer)
        {
            var existingReviewer = _context.Reviewers.FirstOrDefault(r => r.Id == reviewerId);
            if (existingReviewer == null)
                return null;
            existingReviewer.FirstName = reviewer.FirstName;
            existingReviewer.LastName = reviewer.LastName;
            await _context.SaveChangesAsync();
            return existingReviewer;
        }
    }
}
