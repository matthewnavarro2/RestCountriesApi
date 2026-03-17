using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;
using RestCountries.Api.Models;
using Xunit;

namespace RestCountries.Test
{
    public class RestCountriesControllerTests : IClassFixture<RestCountriesApiFactory>
    {
        private readonly HttpClient _client;




        public RestCountriesControllerTests(RestCountriesApiFactory factory)
        {
            _client = factory.CreateClient();
        }
        
        // T1 Get all RestCountries 
        [Fact]
        public async Task GetAllCountries_Returns200()
        {
            var response = await _client.GetAsync("/api/restcountries");
            // checks if status code is 200 if so pass
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        // T2 GET rest countries by name
        [Fact]
        public async Task GetCountryByName_ValidName_Returns200()
        {
            var name = "Germany";

            var response = await _client.GetAsync($"/api/restcountries/{name}");
            // checks if status code is 200 and if so pass
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var country = await response.Content.ReadFromJsonAsync<Country>();
            // checks if not null if so pass
            Assert.NotNull(country);
        }

        // T3 - GET rest country by invalid name
        [Fact]
        public async Task GetCountryByName_InvalidName_Returns404()
        {
            var name = "TestMcTestersonLand";

            var response = await _client.GetAsync($"/api/restcountries/{name}");
            // checks if status code is 404 if so pass
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        // T4 - POST a new rest country
        [Fact]
        public async Task PostCountry_Returns201()
        {
            var country = new Country
            {
                Name = new CountryName { Common = "TestLandia" },
                Capital = new List<string> { "Test McCity" },
                Region = "Europe",
                Population = 1000000,
                Flags = new CountryFlags { Emoji = "🏳️" }
                };

            var response = await _client.PostAsJsonAsync("/api/restcountries", country);
            // checks if the status code is 201 if so pass
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            // Checks if added is not Null, and Checks if added name matches "TestLandia"
            var added = await response.Content.ReadFromJsonAsync<Country>();
            Assert.NotNull(added);
            Assert.Equal("TestLandia", added.Name?.Common);
        }

        // T5 - DELETE an existing rest country
        [Fact]
        public async Task DeleteCountry_ExistingEntry_Returns204()
        {
            var country = new Country
            {
                Name = new CountryName { Common = "DeleteLand" },
                Capital = new List<string> { "Delete City" },
                Region = "Europe",
                Population = 500000,
                Flags = new CountryFlags { Emoji = "🏳️" }
            };

            await _client.PostAsJsonAsync("/api/restcountries", country);

            var response = await _client.DeleteAsync("/api/restcountries/DeleteLand");
            // if 204 is returned pass!
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }

    }
}

