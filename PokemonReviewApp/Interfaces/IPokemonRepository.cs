using PokemonReviewApp.DTOs;
using PokemonReviewApp.Models;

namespace PokemonReviewApp.Interfaces
{
    public interface IPokemonRepository
    {
        Task<ICollection<Pokemon>> GetPokemonsAsync();
        Task<Pokemon> GetPokemonByIdAsync(int pokeId);
        Task<Pokemon> GetNameAsync(string name);
        Task<Decimal> GetPokemonRating(int pokeId);
        Task<ICollection<Owner?>> GetOwnerByPokemonIdAsync(int pokeId);
        Task<Pokemon> CreateAsync(int ownerId,int categoryId,Pokemon pokemon);
        Task<Pokemon> UpdateAsync(int pokeId ,int ownerId, int categoryId, Pokemon pokemon);
        Task<Pokemon> DeleteAsync(int pokeId);
        Task<bool> PokemonExistsAsync(string name);
        Task<bool> PokemonExistsAsync(int pokeId);
    }
}
