using Microsoft.AspNetCore.Mvc;
using RestCountries.Api.Models;
using RestCountries.Api.Services;

namespace RestCountries.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RestCountriesController : ControllerBase
    {
        private readonly ICountryService _countryService;

        public RestCountriesController(ICountryService countryService)
        {
            _countryService = countryService;
        }

        // GET all countries from API /api/countries
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var countries = await _countryService.GetAllCountriesAsync();
            return Ok(countries);
        }

        // GET Country by name /api/countries/{name}
        [HttpGet("{name}")]
        public async Task<IActionResult> GetCountryByName(string name)
        {
            var countryName = await _countryService.GetCountryByNameAsync(name);

            if (countryName is null)
                return NotFound();
            return Ok(countryName);
        }

        // POST adding a country /api/countries
        [HttpPost]
        public async Task<IActionResult> AddCountry([FromBody] Country country)
        {
            var addedCountry = await _countryService.AddCountryAsync(country);
            return CreatedAtAction(nameof(GetCountryByName), new { name = addedCountry.Name?.Common }, addedCountry);
        }

        // PUT update the country by looking for the old name and passing a updated name  /api/countries/{name}
        [HttpPut("{name}")]
        public async Task<IActionResult> UpdateCountry(string name, [FromBody] Country updated)
        {
            var country = await _countryService.UpdateCountryAsync(name, updated);

            if (country is null)
                return NotFound();

            return Ok(country);
        }

        // DELETE delete by removing a Country /api/countries/{name}
        [HttpDelete("{name}")]
        public async Task<IActionResult> Delete(string name)
        {
            var deleted = await _countryService.DeleteCountryAsync(name);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
