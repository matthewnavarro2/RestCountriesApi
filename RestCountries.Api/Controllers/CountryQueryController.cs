using Microsoft.AspNetCore.Mvc;
using RestCountries.Api.Models;
using RestCountries.Api.Services;

namespace RestCountries.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CountryQueryController : ControllerBase
    {
        private readonly ICountryQueryService _countryQueryService;

        public CountryQueryController(ICountryQueryService countryQueryService)
        {
            _countryQueryService = countryQueryService;
        }

        [HttpGet("region/{region}")]
        public async Task<IActionResult> GetCountriesByRegion(string region)
        {
            var countries = await _countryQueryService.GetCountriesByRegionAsync(region);
            return Ok(countries);
        }

        [HttpGet("sorted")]
        public async Task<IActionResult> GetCountriesSortedByPopulation()
        {
            var countries = await _countryQueryService.GetCountriesSortedByPopulationAsync();
            return Ok(countries);
        }

        [HttpGet("mostpopulous")]
        public async Task<IActionResult> GetMostPopulousCountry()
        {
            var countries = await _countryQueryService.GetMostPopulousCountryAsync();
            if (countries is null)
                return NotFound();
            return Ok(countries);
        }

        [HttpGet("byregion")]
        public async Task<IActionResult> GetCountryNamesByRegion()
        {
            var countries = await _countryQueryService.GetCountryNamesByRegionAsync();
            return Ok(countries);
        }

        [HttpGet("population/{threshold}")]
        public async Task<IActionResult> GetCountriesWithPopulationOver(long threshold)
        {
            var countries = await _countryQueryService.GetCountriesWithPopulationOverAsync(threshold);
            return Ok(countries);
        }

        [HttpGet("populationbyregion")]
        public async Task<IActionResult> GetTotalPopulationByRegion()
        {
            var countries = await _countryQueryService.GetTotalPopulationByRegionAsync();
            return Ok(countries);
        }

        [HttpGet("top/{n}")]
        public async Task<IActionResult> GetTopNCountriesByPopulation(int n)
        {
            var countries = await _countryQueryService.GetTopNCountriesByPopulationAsync(n);
            return Ok(countries);
        }
    }

}
