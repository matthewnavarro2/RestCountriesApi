using RestCountries.Api.Models;
using System.Net.Http.Json;
using System.Reflection.Metadata.Ecma335;

namespace RestCountries.Api.Services
{
    public class CountryService : ICountryService
    {
        // Country Service must use an HTTP Client to call RestCountries.Api
        // Country Service will be used by RestCountriesController.cs
        private readonly HttpClient _httpClient;
        private static readonly List<Country> _inMemoryCountries = new();

        public CountryService(HttpClient httpClient) 
        {
            _httpClient = httpClient;
        }
        public async Task<Country> AddCountryAsync(Country country)
        {
            _inMemoryCountries.Add(country);
            return country;
        }

        public async Task<bool> DeleteCountryAsync(string name)
        {
            // Check if this Country exists inside _inMemoryCountries, if not don't do anything
            var exists = _inMemoryCountries.FirstOrDefault((c) => c.Name?.Common == name);

            if (exists is null) 
                return false;

            _inMemoryCountries.Remove(exists);
            return true;
        }

        public async Task<IEnumerable<Country>> GetAllCountriesAsync()
        {
            var response = await _httpClient.GetFromJsonAsync<IEnumerable<Country>>("all?fields=name,capital,region,population,flags");
            return response ?? Enumerable.Empty<Country>();
        }

        public async Task<Country?> GetCountryByNameAsync(string name)
        {
            var response = await _httpClient.GetAsync($"name/{name}?fullText=true&fields=name,capital,region,population,flags");

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();

            var countries = await response.Content.ReadFromJsonAsync<IEnumerable<Country>>();
            return countries?.FirstOrDefault();
        }

        public async Task<Country?> UpdateCountryAsync(string name, Country updated)
        {
            var existing = _inMemoryCountries.FirstOrDefault(c => c.Name?.Common == name);

            if (existing is null)
                return null;

            _inMemoryCountries.Remove(existing);
            _inMemoryCountries.Add(updated);
            return updated;
        }
    }
}
