using PokemonReviewApp.DTOs;
using PokemonReviewApp.Models;

namespace PokemonReviewApp.Interfaces
{
    public interface ICountryRepository
    {
        Task<ICollection<Country>> GetAllAsync();
        Task<Country?> GetByIdAsync(int countryId);
        Task<Country?> GetByOwnerAsync(int ownerId);
        Task<bool> CountryExistsAsync(int countryId);
        Task<Country> CreateAsync(Country country);
        Task<Country> UpdateAsync(int countryId, CountryDto updateDto);
        Task<Country> DeleteAsync(int countryId);
        Task<ICollection<Owner>> GetOwnersFromACountryAsync(int countryId);
    }
}
