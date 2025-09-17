using Microsoft.EntityFrameworkCore;
using PokemonReviewApp.Data;
using PokemonReviewApp.DTOs;
using PokemonReviewApp.Interfaces;
using PokemonReviewApp.Models;

namespace PokemonReviewApp.Repositorys
{
    public class CountryRepository : ICountryRepository
    {
        private readonly ApplicationDBContext _context;
        public CountryRepository(ApplicationDBContext context)
        {
            _context = context;
        }
        public async Task<bool> CountryExistsAsync(int countryId)
        {
            return await _context.Countries.AnyAsync(c => c.Id == countryId);
        }

        public async Task<Country> CreateAsync(Country country)
        {
            await _context.Countries.AddAsync(country);
            await _context.SaveChangesAsync();
            return country;
        }

        public async Task<Country> DeleteAsync(int countryId)
        {
            var existingCountry = _context.Countries.FirstOrDefault(c => c.Id == countryId);
            if (existingCountry == null)
                return null;
            _context.Countries.Remove(existingCountry);
            await _context.SaveChangesAsync();
            return existingCountry;
        }

        public async Task<ICollection<Country>> GetAllAsync()
        {
            return await _context.Countries.ToListAsync();
        }

        public async Task<Country?> GetByIdAsync(int countryId)
        {
            return await _context.Countries.FirstOrDefaultAsync(c => c.Id == countryId);
        }

        public async Task<Country?> GetByOwnerAsync(int ownerId)
        {
            return await _context.Owners
                .Where(o => o.Id == ownerId)
                .Select(o => o.Country)
                .FirstOrDefaultAsync();
        }

        public async Task<ICollection<Owner>> GetOwnersFromACountryAsync(int countryId)
        {
            return await _context.Owners
                .Where(o => o.Country != null && o.Country.Id == countryId)
                .ToListAsync();
        }

        public async Task<Country> UpdateAsync(int countryId, CountryDto updateDto)
        {
            var existingCountry = _context.Countries.FirstOrDefault(c => c.Id == countryId);
            if (existingCountry == null)
                return null;
            existingCountry.Name = updateDto.Name;
            return await _context.SaveChangesAsync().ContinueWith(t => existingCountry);

        }
    }
}
