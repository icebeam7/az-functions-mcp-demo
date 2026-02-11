using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Extensions.Mcp;
using Microsoft.Extensions.Logging;

namespace My.Functions;

public class RecipeMcpTrigger
{
    private ILogger<RecipeMcpTrigger> _logger;
    private readonly RecipeService _recipeService;

    public RecipeMcpTrigger(ILogger<RecipeMcpTrigger> logger, RecipeService recipeService)
    {
        _logger = logger;
        _recipeService = recipeService;
    }

    [Function(nameof(RecipeMcpTrigger))]
    public async Task<string> Run(
        [McpToolTrigger(
            nameof(RecipeMcpTrigger), 
            "Get a recommended Christmas recipe")] ToolInvocationContext context
    )
    {
        _logger.LogInformation("Fetching recommended Christmas recipe...");

        try
        {
            var recipe = await _recipeService.GetChristmasRecipeAsync();
            return recipe;
        }
        catch (Exception ex)
        {
            return $"Error fetching recipe: {ex.Message}";
        }
    }
}
