using System.ComponentModel.DataAnnotations;

namespace Cauldron.Models;
public class RecipeIngredient
  {
  public int RecipeId {get; set; }
  public Recipe? Recipe { get; set; }

  [Required(ErrorMessage = "Please enter a valid ingredient")]
  public string Ingredient { get; set; } = string.Empty;

  [Required(ErrorMessage = "Quantity/Measurement is required")]
  public string Quantity { get; set; } = string.Empty;
}
