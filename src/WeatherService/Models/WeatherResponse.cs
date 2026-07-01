namespace WeatherService.Models;

public class WeatherResponse
{
    public string City { get; set; } = string.Empty;

    public string Country { get; set; } = string.Empty;

    public double TemperatureCelsius { get; set; }

    public double FeelsLikeCelsius { get; set; }

    public int Humidity { get; set; }

    public double WindKph { get; set; }

    public string Condition { get; set; } = string.Empty;

    public string ConditionIcon { get; set; } = string.Empty;

    public string LocalTime { get; set; } = string.Empty;
}
