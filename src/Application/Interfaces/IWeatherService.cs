using Domain.Entities;

namespace Application.Interfaces;

public interface IWeatherService
{
    IReadOnlyCollection<WeatherForecast> GetForecasts();
}
