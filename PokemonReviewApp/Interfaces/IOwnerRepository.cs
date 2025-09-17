using PokemonReviewApp.DTOs;
using PokemonReviewApp.Models;

namespace PokemonReviewApp.Interfaces
{
    public interface IOwnerRepository
    {
        Task<ICollection<Owner>> GetAllAsync();
        Task<Owner> GetByIdAsync(int ownerId);

        Task<ICollection<Pokemon>> GetByOwnerIdAsync(int ownerId);
        Task<Owner> CreateAsync(int countryId, Owner owner);
        Task<Owner> UpdateAsync(int ownerId, int countryId, OwnerDto ownerDto);
        Task<Owner> DeleteAsync(int ownerId);
        Task<bool> OwnerExistsAsync(int ownerId);

    }
}
