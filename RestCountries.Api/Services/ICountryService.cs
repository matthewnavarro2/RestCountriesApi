using RestCountries.Api.Models;

namespace RestCountries.Api.Services
{
    public interface ICountryService
    {
        Task<IEnumerable<Country>> GetAllCountriesAsync();
        Task<Country?> GetCountryByNameAsync(string name);
        Task<Country> AddCountryAsync(Country country);
        Task<Country?> UpdateCountryAsync(string name, Country updated);
        Task<bool> DeleteCountryAsync(string name); 
    }
}
