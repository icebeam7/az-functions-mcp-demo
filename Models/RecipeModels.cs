public class MealResponse
{
    public Meal[]? Meals { get; set; }
}

public class MealDetailResponse
{
    public MealDetail[]? Meals { get; set; }
}

public class Meal
{
    public string? IdMeal { get; set; }
    public string? StrMeal { get; set; }
    public string? StrMealThumb { get; set; }
}

public class MealDetail
{
    public string? StrMeal { get; set; }
    public string? StrInstructions { get; set; }
    public string? StrMealThumb { get; set; }
}