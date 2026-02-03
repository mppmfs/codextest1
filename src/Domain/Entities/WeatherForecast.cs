namespace Domain.Entities;

public sealed class WeatherForecast
{
    public DateOnly Date { get; init; }

    public int TemperatureC { get; init; }

    public string Summary { get; init; } = string.Empty;

    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
