using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Options;
using WeatherService.Models;
using WeatherService.Models.External;

namespace WeatherService.Services;

public class ExternalWeatherClient
{
    private readonly HttpClient _httpClient;
    private readonly WeatherApiSettings _settings;

    public ExternalWeatherClient(HttpClient httpClient, IOptions<WeatherApiSettings> settings)
    {
        _httpClient = httpClient;
        _settings = settings.Value;
    }

    public async Task<WeatherResponse?> GetWeatherAsync(string city)
    {
        string encodedCity = Uri.EscapeDataString(city);
        string url = $"{_settings.BaseUrl.TrimEnd('/')}/api/forecast?q={encodedCity}";

        HttpResponseMessage response = await _httpClient.GetAsync(url);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        string json = await response.Content.ReadAsStringAsync();
        ExternalForecastResponse? forecast = JsonSerializer.Deserialize<ExternalForecastResponse>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        if (forecast?.Location == null || forecast.Current == null)
        {
            return null;
        }

        var weather = new WeatherResponse
        {
            City = forecast.Location.Name,
            Country = forecast.Location.Country,
            TemperatureCelsius = forecast.Current.Temp_c,
            FeelsLikeCelsius = forecast.Current.Feelslike_c,
            Humidity = forecast.Current.Humidity,
            WindKph = forecast.Current.Wind_kph,
            Condition = forecast.Current.Condition?.Text ?? "Unknown",
            ConditionIcon = forecast.Current.Condition?.Icon ?? string.Empty,
            LocalTime = forecast.Location.Localtime
        };

        return weather;
    }
}
