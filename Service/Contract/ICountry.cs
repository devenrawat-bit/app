using Data.Entities;
using Model;

namespace Service.Contract
{
    public interface ICountry
    {
        Task<IEnumerable<Country>> GetAllCountriesAsync();
        Task<Country> GetCountryByIdAsync(int id);
        Task AddCountry(AddCountry model);
        Task UpdateCountry(UpdateCountry model);
        Task DeleteCountry(int id);

    }
}
