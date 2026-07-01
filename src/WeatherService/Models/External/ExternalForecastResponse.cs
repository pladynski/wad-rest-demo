namespace WeatherService.Models.External;

public class ExternalForecastResponse
{
    public ExternalLocation? Location { get; set; }

    public ExternalCurrent? Current { get; set; }
}

public class ExternalLocation
{
    public string Name { get; set; } = string.Empty;

    public string Country { get; set; } = string.Empty;

    public string Localtime { get; set; } = string.Empty;
}

public class ExternalCurrent
{
    public double Temp_c { get; set; }

    public double Feelslike_c { get; set; }

    public int Humidity { get; set; }

    public double Wind_kph { get; set; }

    public ExternalCondition? Condition { get; set; }
}

public class ExternalCondition
{
    public string Text { get; set; } = string.Empty;

    public string Icon { get; set; } = string.Empty;
}
