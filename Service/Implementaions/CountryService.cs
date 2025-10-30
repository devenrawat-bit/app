using Data.Entities;
using Service.Contract;
using Microsoft.EntityFrameworkCore;
using Data.Identities;
using Model;

namespace Service.Implementations
{
    public class CountryService : ICountry
    {
        private readonly AppDbContext _context;

        public CountryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Country>> GetAllCountriesAsync()
        {
            return await _context.Countries.ToListAsync();
        }

        public async Task<Country> GetCountryByIdAsync(int id)
        {
            var result = await _context.Countries.FirstOrDefaultAsync(c => c.Id == id);
            return result!;

        }
        public async Task AddCountry(AddCountry model)
        {
            var result = new Country
            {
                CountryName = model.CountryName
            };
            _context.Countries.Add(result);
            await _context.SaveChangesAsync();
        }

        public Task UpdateCountry(UpdateCountry model)
        {
            var country = _context.Countries.FirstOrDefault(c => c.Id == model.Id);
            country.CountryName = model.Name;
            _context.Countries.Update(country);
            return _context.SaveChangesAsync();
        }
        public Task DeleteCountry(int id)
        {
            var country = _context.Countries.FirstOrDefault(c => c.Id == id);
            _context.Countries.Remove(country);
            return _context.SaveChangesAsync();
        }
    }
}

