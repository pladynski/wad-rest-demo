using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WeatherService.Models;
using WeatherService.Services;

namespace WeatherService.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class WeatherController : ControllerBase
{
    private readonly ExternalWeatherClient _weatherClient;

    public WeatherController(ExternalWeatherClient weatherClient)
    {
        _weatherClient = weatherClient;
    }

    [HttpGet]
    public async Task<ActionResult<WeatherResponse>> GetWeather([FromQuery] string city)
    {
        if (string.IsNullOrWhiteSpace(city))
        {
            return BadRequest("City name is required.");
        }

        WeatherResponse? weather = await _weatherClient.GetWeatherAsync(city);

        if (weather == null)
        {
            return NotFound($"Weather data not found for city '{city}'.");
        }

        return Ok(weather);
    }
}
