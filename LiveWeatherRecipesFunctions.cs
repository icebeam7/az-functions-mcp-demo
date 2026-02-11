using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Extensions.Mcp;
using Microsoft.Extensions.Logging;

namespace My.Functions;

public class LiveWeatherRecipesFunctions
{
    private ILogger<LiveWeatherRecipesFunctions> _logger;
    private readonly WeatherService _weatherService;

    public LiveWeatherRecipesFunctions(ILogger<LiveWeatherRecipesFunctions> logger, 
        WeatherService weatherService)
    {
        _logger = logger;
        _weatherService = weatherService;
    }

    [Function(nameof(LiveWeatherRecipesFunctions))]
    public async Task<string> Run(
        [McpToolTrigger(nameof(LiveWeatherRecipesFunctions), 
        "Get current weather information for a specific city")] ToolInvocationContext context,
            [McpToolProperty(
            nameof(city), 
            "The name of the city.")] string? city

    )
    {
    try
        {
            var weather = await _weatherService.GetWeather(city);

            if (weather?.Main != null && weather?.Weather?.Length > 0)
            {
                return $"{weather.Name}: {weather.Main.Temp}°C, {weather.Weather[0].Description}. " +
                       $"Feels like: {weather.Main.Feels_Like}°C, Humidity: {weather.Main.Humidity}%";
            }
            
            return $"Could not retrieve weather information for {city}. Please check the city name and try again.";
        }
        catch (Exception ex)
        {
            return $"Error retrieving weather information: {ex.Message}";
        }
    }
}
