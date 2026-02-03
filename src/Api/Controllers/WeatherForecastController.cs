using Application.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class WeatherForecastController(IWeatherService weatherService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyCollection<WeatherForecast>), StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyCollection<WeatherForecast>> Get()
    {
        return Ok(weatherService.GetForecasts());
    }
}
