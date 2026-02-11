public class WeatherResponse
{
    public string? Name { get; set; }
    public MainWeather? Main { get; set; }
    public Weather[]? Weather { get; set; }
}

public class MainWeather
{
    public double Temp { get; set; }
    public double Feels_Like { get; set; }
    public int Humidity { get; set; }
}

public class Weather
{
    public string? Main { get; set; }
    public string? Description { get; set; }
}