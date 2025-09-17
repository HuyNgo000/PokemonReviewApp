using Microsoft.EntityFrameworkCore;
using PokemonReviewApp.Data;
using PokemonReviewApp.DTOs;
using PokemonReviewApp.Interfaces;
using PokemonReviewApp.Models;

namespace PokemonReviewApp.Repositorys
{
    public class PokemonRepository : IPokemonRepository
    {
        private readonly ApplicationDBContext _context;

        public PokemonRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<Pokemon> CreateAsync(int categoryId, int ownerId, Pokemon pokemon)
        {
            // Gán Category
            var pokemonCategory = new PokemonCategory
            {
                Pokemon = pokemon,
                CategoryId = categoryId
            };

            // Gán Owner
            var pokemonOwner = new PokemonOwner
            {
                Pokemon = pokemon,
                OwnerId = ownerId
            };

            pokemon.PokemonCategories = new List<PokemonCategory> { pokemonCategory };
            pokemon.PokemonOwners = new List<PokemonOwner> { pokemonOwner };

            await _context.Pokemons.AddAsync(pokemon);
            await _context.SaveChangesAsync();

            return pokemon;
        }

        public async Task<Pokemon> DeleteAsync(int pokeId)
        {
            var pokemon = _context.Pokemons.FirstOrDefault(p => p.Id == pokeId);
            if (pokemon == null)
                return null;
            _context.Pokemons.Remove(pokemon);
            await _context.SaveChangesAsync();
            return pokemon;
        }

        public async Task<Pokemon> GetNameAsync(string name)
        {
            return await _context.Pokemons.Where(p => p.Name == name).FirstOrDefaultAsync();
        }

        public async Task<ICollection<Owner?>> GetOwnerByPokemonIdAsync(int pokeId)
        {
            return await _context.PokemonOwners
                .Where(p => p.Pokemon.Id == pokeId).Select(o => o.Owner).ToListAsync();
        }

        public async Task<Pokemon> GetPokemonByIdAsync(int pokeId)
        {
            return await _context.Pokemons.FirstOrDefaultAsync(p => p.Id == pokeId);
        }

        public async Task<decimal> GetPokemonRating(int pokeId)
        {
            var review = _context.Reviews.Where(p => p.Pokemon.Id == pokeId);
            if (review.Count() <= 0)
            {
                return 0;
            }
            return ((decimal)review.Sum(r => r.Rating) / review.Count());

        }

        public async Task<ICollection<Pokemon>> GetPokemonsAsync()
        {
            return await _context.Pokemons.Include(r => r.Reviews).ToListAsync();
        }


        

        public async Task<bool> PokemonExistsAsync(int pokeId)
        {
            return await _context.Pokemons.AnyAsync(p => p.Id == pokeId);
        }

        public async Task<bool> PokemonExistsAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            string normalizedName = name.Trim().ToUpper();

            return await _context.Pokemons
                .AnyAsync(p => p.Name.Trim().ToUpper() == normalizedName);
        }

        public async Task<Pokemon> UpdateAsync(int pokeId, int ownerId, int categoryId, Pokemon pokemon)
        {
            var existingPokemon = await _context.Pokemons
        .Include(p => p.PokemonOwners)
        .Include(p => p.PokemonCategories)
        .FirstOrDefaultAsync(p => p.Id == pokeId);

            if (existingPokemon == null)
                return null;

            // Cập nhật field cơ bản
            existingPokemon.Name = pokemon.Name;
            existingPokemon.BirthDate = pokemon.BirthDate;

            //// Cập nhật quan hệ (Owner & Category)
            //existingPokemon.PokemonOwners.Clear();
            //existingPokemon.PokemonOwners.Add(new PokemonOwner
            //{
            //    OwnerId = ownerId,
            //    PokemonId = existingPokemon.Id
            //});

            //existingPokemon.PokemonCategories.Clear();
            //existingPokemon.PokemonCategories.Add(new PokemonCategory
            //{
            //    CategoryId = categoryId,
            //    PokemonId = existingPokemon.Id
            //});

            await _context.SaveChangesAsync();

            return existingPokemon;
        }
    }
}
