using System.Text.Json;

public class RecipeService
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions options = new JsonSerializerOptions
    {
        PropertyNameCaseInsensitive = true
    };

    public RecipeService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<string> GetChristmasRecipeAsync()
    {
        try
        {
            var response = await _httpClient.GetStringAsync(
                "https://www.themealdb.com/api/json/v1/1/filter.php?a=British");
            var meals = JsonSerializer.Deserialize<MealResponse>(response, options);

            if (meals?.Meals?.Length > 0)
            {
                var random = new Random();
                var meal = meals.Meals[random.Next(meals.Meals.Length)];
                
                // Get recipe details
                var detailResponse = await _httpClient.GetStringAsync(
                    $"https://www.themealdb.com/api/json/v1/1/lookup.php?i={meal.IdMeal}");
                var mealDetail = JsonSerializer.Deserialize<MealDetailResponse>(detailResponse, options);
                
                if (mealDetail?.Meals?.Length > 0)
                {
                    var details = mealDetail.Meals[0];
                    var instructions = details.StrInstructions != null 
                        ? details.StrInstructions.Substring(0, Math.Min(200, details.StrInstructions.Length))
                        : "No instructions available";
                    
                    return $"Recommended Christmas Recipe: **{details.StrMeal}**\n\n" +
                           $"Instructions: {instructions}...\n\n" +
                           $"Image: {details.StrMealThumb}";
                }
            }
            return "Recommended Christmas Recipe: Try making homemade gingerbread cookies with festive spices!";
        }
        catch (Exception)
        {
            return "Recommended Christmas Recipe: Try making homemade gingerbread cookies with festive spices!";
        }
    }
}
    