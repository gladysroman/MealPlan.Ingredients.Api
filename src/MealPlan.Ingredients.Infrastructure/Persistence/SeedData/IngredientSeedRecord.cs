using System.Text.Json.Serialization;

namespace MealPlan.Ingredients.Infrastructure.Persistence.SeedData;

internal sealed class IngredientSeedRecord
{
    [JsonPropertyName("ingredient_id")]
    public string IngredientId { get; init; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("category")]
    public string Category { get; init; } = string.Empty;

    [JsonPropertyName("allergens")]
    public List<string> Allergens { get; init; } = [];

    [JsonPropertyName("default_serving_g")]
    public int DefaultServingG { get; init; }

    [JsonPropertyName("prep_minutes")]
    public int PrepMinutes { get; init; }

    [JsonPropertyName("cook_minutes")]
    public int CookMinutes { get; init; }

    [JsonPropertyName("cooking_step")]
    public string CookingStep { get; init; } = string.Empty;

    [JsonPropertyName("nutrition_per_100g")]
    public NutritionSeedRecord NutritionPer100G { get; init; } = new();

    [JsonPropertyName("created_date")]
    public DateTime CreatedDate { get; init; }

    [JsonPropertyName("updated_date")]
    public DateTime UpdatedDate { get; init; }
}

internal sealed class NutritionSeedRecord
{
    [JsonPropertyName("calories")]
    public int Calories { get; init; }

    [JsonPropertyName("carbs_g")]
    public decimal CarbsG { get; init; }

    [JsonPropertyName("protein_g")]
    public decimal ProteinG { get; init; }

    [JsonPropertyName("fat_g")]
    public decimal FatG { get; init; }
}
