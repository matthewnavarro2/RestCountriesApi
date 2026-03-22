using RestCountries.Api.Models;

namespace RestCountries.Api.Services
{
    public class CountryQueryService : ICountryQueryService
    {
        private readonly ICountryService _countryService;

        public CountryQueryService(ICountryService countryService)
        {
            _countryService = countryService;
        }

        public async Task<IEnumerable<Country>> GetCountriesByRegionAsync(string region)
        {
            var countries = await _countryService.GetAllCountriesAsync();
            return countries.Where(c => c.Region == region);
        }

        public async Task<IEnumerable<Country>> GetCountriesSortedByPopulationAsync()
        {
            var countries = await _countryService.GetAllCountriesAsync();
            return countries.OrderByDescending(c => c.Population);
        }

        public async Task<Country?> GetMostPopulousCountryAsync()
        {
            var country = await _countryService.GetAllCountriesAsync();
            return country.MaxBy(c => c.Population);
        }
        public async Task<Dictionary<string, IEnumerable<string>>> GetCountryNamesByRegionAsync()
        {
            var countries = await _countryService.GetAllCountriesAsync();
            return countries
                .GroupBy(c => c.Region)
                .ToDictionary(
                    kvp => kvp.Key ?? "Unknown",
                    kvp => kvp.Select(c => c.Name?.Common)
                              .Where(name => name != null)
                              .Cast<string>()
                );
        }
        public async Task<IEnumerable<Country>> GetCountriesWithPopulationOverAsync(long threshold)
        {
            var countries = await _countryService.GetAllCountriesAsync();
            return countries.Where(c => c.Population > threshold);  
        }
        public async Task<Dictionary<string, long>> GetTotalPopulationByRegionAsync()
        {
            var countries = await _countryService.GetAllCountriesAsync();
            return countries
                .GroupBy(c => c.Region)
                .ToDictionary(
                    kvp => kvp.Key ?? "Unknown",
                    kvp => kvp.Sum(c => c.Population)
                );
        }
        public async Task<IEnumerable<Country>> GetTopNCountriesByPopulationAsync(int n)
        {
            var countries = await _countryService.GetAllCountriesAsync();
            return countries
                .OrderByDescending(c => c.Population)
                .Take(n);
        }
    }
}
