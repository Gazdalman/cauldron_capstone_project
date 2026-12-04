namespace Cauldron.Services;

public static class IngredientMatcher
{
  public static bool Matches(string? ingredient, IEnumerable<string> pantryIngredients)
  {
    return pantryIngredients.Any(pantryIngredient => Matches(ingredient, pantryIngredient));
  }

  public static bool Matches(string? ingredient, string? pantryIngredient)
  {
    if (string.IsNullOrWhiteSpace(ingredient) || string.IsNullOrWhiteSpace(pantryIngredient))
    {
      return false;
    }

    var normalizedIngredient = ingredient.Trim();
    var normalizedPantryIngredient = pantryIngredient.Trim();
    return normalizedIngredient.Contains(normalizedPantryIngredient, StringComparison.OrdinalIgnoreCase)
      || normalizedPantryIngredient.Contains(normalizedIngredient, StringComparison.OrdinalIgnoreCase);
  }
}
