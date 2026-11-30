namespace MealPlan.Ingredients.Domain.Entities;

public class Ingredient
{
    public string IngredientId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public List<string> Allergens { get; set; } = [];
    public int DefaultServingG { get; set; }
    public int PrepMinutes { get; set; }
    public int CookMinutes { get; set; }
    public string CookingStep { get; set; } = string.Empty;
    public NutritionInfo NutritionPer100G { get; set; } = new();
    public DateTime CreatedDate { get; set; }
    public DateTime UpdatedDate { get; set; }
}
