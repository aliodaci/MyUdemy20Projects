using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project6_ApiWeather.Context;
using Project6_ApiWeather.Entities;

namespace Project6_ApiWeather.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WeathersController : ControllerBase
    {
        WeatherContext weatherContext = new WeatherContext();
        [HttpGet]
        public IActionResult WeatherCityList()
        {
            var weathers = weatherContext.Cities.ToList();
            if (weathers == null || !weathers.Any())
            {
                return NotFound("No weather data found.");
            }
            return Ok(weathers);
        }
        [HttpPost]
        public IActionResult AddWeather(City city)
        {
            if (city == null)
            {
                return BadRequest("City data is null.");
            }
            weatherContext.Cities.Add(city);
            weatherContext.SaveChanges();
            return CreatedAtAction(nameof(WeatherCityList), new { id = city.CityId }, city);
        }
        [HttpDelete]
        public IActionResult DeleteWeather(int id)
        {
            var city = weatherContext.Cities.Find(id);
            if (city == null)
            {
                return NotFound($"City with ID {id} not found.");
            }
            weatherContext.Cities.Remove(city);
            weatherContext.SaveChanges();
            return NoContent();
        }

        [HttpPut("{id}")]
        public IActionResult EditWeather(City city)
        {
            if (city == null)
            {
                return BadRequest("City data is null.");
            }
            var existingCity = weatherContext.Cities.Find(city.CityId);
            if (existingCity == null)
            {
                return NotFound($"City with ID {city.CityId} not found.");
            }
            existingCity.CityName = city.CityName;
            existingCity.Country = city.Country;
            existingCity.Temp = city.Temp;
            existingCity.Details = city.Details;
            weatherContext.SaveChanges();
            return NoContent();
        }
        [HttpGet("{id}")]
        public IActionResult GetWeatherById(int id)
        {
            var city = weatherContext.Cities.Find(id);
            if (city == null)
            {
                return NotFound($"City with ID {id} not found.");
            }
            return Ok(city);
        }
        [HttpGet("TotalCityCount")]
        public IActionResult TotalCityCount()
        {
            var count = weatherContext.Cities.Count();
            return Ok(new { TotalCities = count });
        }
        [HttpGet("MaxCİtyTemperature")]
        public IActionResult MaxCityTemperature()
        {
            var maxTemp = weatherContext.Cities.Max(c => c.Temp);
            var cityWithMaxTemp = weatherContext.Cities.FirstOrDefault(c => c.Temp == maxTemp);
            if (cityWithMaxTemp == null)
            {
                return NotFound("No cities found.");
            }
            return Ok(new { City = cityWithMaxTemp.CityName, Temperature = maxTemp });
        }
        [HttpGet("MinCityTemperature")]
        public IActionResult MinCityTemperature()
        {
            var minTemp = weatherContext.Cities.Min(c => c.Temp);
            var cityWithMinTemp = weatherContext.Cities.FirstOrDefault(c => c.Temp == minTemp);
            if (cityWithMinTemp == null)
            {
                return NotFound("No cities found.");
            }
            return Ok(new { City = cityWithMinTemp.CityName, Temperature = minTemp });
        }
    }
}
