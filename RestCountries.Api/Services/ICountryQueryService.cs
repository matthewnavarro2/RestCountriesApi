using RestCountries.Api.Models;

namespace RestCountries.Api.Services
{
    public interface ICountryQueryService
    {
        // if you are expecting a list it will need to return an Enumerable
        // GetMostPopulousCountryAsync is the only one that returns one country.
        // Others will specify a Dictionary or a "retuns all or return N countries which would be an Enumerable
        Task<IEnumerable<Country>> GetCountriesByRegionAsync(string region);
        Task<IEnumerable<Country>> GetCountriesSortedByPopulationAsync();
        Task<Country?> GetMostPopulousCountryAsync();
        Task<Dictionary<string, IEnumerable<string>>> GetCountryNamesByRegionAsync();
        Task<IEnumerable<Country>> GetCountriesWithPopulationOverAsync(long threshold);
        Task<Dictionary<string, long>> GetTotalPopulationByRegionAsync();
        Task<IEnumerable<Country>> GetTopNCountriesByPopulationAsync(int n);
    }
}
