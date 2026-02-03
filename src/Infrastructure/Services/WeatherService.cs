using Application.Interfaces;
using Domain.Entities;

namespace Infrastructure.Services;

public sealed class WeatherService : IWeatherService
{
    private static readonly string[] Summaries =
    [
        "Freezing",
        "Bracing",
        "Chilly",
        "Cool",
        "Mild",
        "Warm",
        "Balmy",
        "Hot",
        "Sweltering",
        "Scorching"
    ];

    public IReadOnlyCollection<WeatherForecast> GetForecasts()
    {
        var start = DateOnly.FromDateTime(DateTime.UtcNow);

        return Enumerable.Range(1, 5)
            .Select(index => new WeatherForecast
            {
                Date = start.AddDays(index),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
    }
}
