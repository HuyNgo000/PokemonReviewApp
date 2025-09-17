using Microsoft.EntityFrameworkCore;
using PokemonReviewApp.Data;
using PokemonReviewApp.DTOs;
using PokemonReviewApp.Interfaces;
using PokemonReviewApp.Models;

namespace PokemonReviewApp.Repositorys
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly ApplicationDBContext _context;
        public ReviewRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<Review> CreateAsync(int pokeId, int reviewerId, Review review)
        {
            var pokemon = _context.Pokemons.FirstOrDefault(p => p.Id == pokeId);
            var reviewer = _context.Reviewers.FirstOrDefault(r => r.Id == reviewerId);
            if (pokemon == null || reviewer == null)
                throw new ArgumentException("Invalid Pokemon ID or Reviewer ID");
            review.Pokemon = pokemon;
            review.Reviewer = reviewer;
            await _context.Reviews.AddAsync(review);
            await _context.SaveChangesAsync();
            return review;
        }

        public async Task<Review> DeleteAsync(int reviewId)
        {
            var existingReview = _context.Reviews.FirstOrDefault(r => r.Id == reviewId);
            if (existingReview == null)
                return null;
            _context.Reviews.Remove(existingReview);
            await _context.SaveChangesAsync();
            return existingReview;
        }

        public async Task<List<Review>> DeleteListAsync(List<Review> reviews)
        {
            _context.Reviews.RemoveRange(reviews);
            await _context.SaveChangesAsync();
            return reviews;
        }

        public async Task<ICollection<Review>> GetAllAsync()
        {
            return await _context.Reviews.ToListAsync();
        }

        public async Task<Review> GetByIdAsync(int reviewId)
        {
            return await _context.Reviews.FirstOrDefaultAsync(r => r.Id == reviewId);
        }

        public async Task<Pokemon> GetPokemonByReviewIdAsync(int reviewId)
        {
            return await _context.Reviews.Where(r => r.Id == reviewId)
                .Select(r => r.Pokemon)
                .FirstOrDefaultAsync();
        }

        public async Task<Reviewer> GetReviewerByReviewIdAsync(int reviewId)
        {
            return await _context.Reviews.Where(r => r.Id == reviewId)
                .Select(r => r.Reviewer)
                .FirstOrDefaultAsync();
        }

        public async Task<ICollection<Review>> GetReviewsByPokemonIdAsync(int pokeId)
        {
            return await _context.Reviews
                .Where(r => r.Pokemon.Id == pokeId)
                .ToListAsync();
        }

        public async Task<ICollection<Review>> GetReviewsByReviewerIdAsync(int reviewerId)
        {
            return await _context.Reviews
                .Where(r => r.Reviewer.Id == reviewerId)
                .ToListAsync();
        }

        public async Task<bool> ReviewExistsAsync(int reviewId)
        {
            return await _context.Reviews.AnyAsync(r => r.Id == reviewId);
        }

        public async Task<Review> UpdateAsync(int reviewId, ReviewDto reviewDto)
        {
            var existingReview = _context.Reviews.FirstOrDefault(r => r.Id == reviewId);
            if (existingReview == null)
                return null;
            existingReview.Title = reviewDto.Title;
            existingReview.Text = reviewDto.Text;
            existingReview.Rating = reviewDto.Rating;
            await _context.SaveChangesAsync();
            return existingReview;
        }
    }
}
