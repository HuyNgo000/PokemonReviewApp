using Microsoft.EntityFrameworkCore;
using PokemonReviewApp.Data;
using PokemonReviewApp.DTOs;
using PokemonReviewApp.Interfaces;
using PokemonReviewApp.Models;

namespace PokemonReviewApp.Repositorys
{
    public class OwnerRepository : IOwnerRepository
    {
        private readonly ApplicationDBContext _context;
        public OwnerRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<Owner> CreateAsync(int countryId, Owner owner)
        {
            var country = _context.Countries.FirstOrDefault(c => c.Id == countryId);
            if (country == null)
                throw new ArgumentException("Invalid country ID");
            owner.Country = country;
            await _context.Owners.AddAsync(owner);
            await _context.SaveChangesAsync();
            return owner;
        }

        public async Task<Owner> DeleteAsync(int ownerId)
        {
            var existingOwner = _context.Owners.FirstOrDefault(o => o.Id == ownerId);
            if (existingOwner == null)
                return null;
            _context.Owners.Remove(existingOwner);
            await _context.SaveChangesAsync();
            return existingOwner;
        }

        public async Task<ICollection<Owner>> GetAllAsync()
        {
            return await _context.Owners.ToListAsync();
        }

        public async Task<Owner> GetByIdAsync(int ownerId)
        {
            return await _context.Owners.FirstOrDefaultAsync(o => o.Id == ownerId);
        }

        public async Task<ICollection<Pokemon>> GetByOwnerIdAsync(int ownerId)
        {
            return await _context.Pokemons
                .Where(p => p.PokemonOwners.Any(o => o.OwnerId == ownerId))
                .ToListAsync();
        }

        public async Task<bool> OwnerExistsAsync(int ownerId)
        {
            return await _context.Owners.AnyAsync(o => o.Id == ownerId);
        }

        public async Task<Owner> UpdateAsync(int ownerId, int countryId, OwnerDto ownerDto)
        {
            var existingOwner = _context.Owners.Include(o => o.Country).FirstOrDefault(o => o.Id == ownerId);
            if (existingOwner == null)
                return null;
            var country = _context.Countries.FirstOrDefault(c => c.Id == countryId);
            if (country == null)
                throw new ArgumentException("Invalid country ID");
            existingOwner.Country = country;
            existingOwner.FirstName = ownerDto.FirstName;
            existingOwner.LastName = ownerDto.LastName;
            await _context.SaveChangesAsync();
            return existingOwner;
        }
    }
}
