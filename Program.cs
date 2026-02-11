using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();

builder.Services
    .AddApplicationInsightsTelemetryWorkerService()
    .AddHttpClient()
    .AddSingleton<WeatherService>(sp =>
    {
        var httpClient = sp.GetRequiredService<HttpClient>();
        var apiKey = "a041e55adf330de58f412e24607b06ef";
        return new WeatherService(httpClient, apiKey);
    })
    .AddSingleton<RecipeService>(sp =>
    {
        var httpClient = sp.GetRequiredService<HttpClient>();
        return new (httpClient);
    })
    .ConfigureFunctionsApplicationInsights();

builder.Build().Run();
