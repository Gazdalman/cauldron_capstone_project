using System.ComponentModel.DataAnnotations;

namespace Cauldron.Models;

public class Recipe
{
  public int Id { get; set; }

  [Required(ErrorMessage = "Recipe must have a title!")]
  [StringLength(100, MinimumLength = 10, ErrorMessage = "Title must be between 10 and 100 characters!")]
  public string Title { get; set; } = string.Empty;

  public string ImageUrl { get; set; } = string.Empty;

  [Required(ErrorMessage = "Recipe must have a description!")]
  [StringLength(250, ErrorMessage = "Description must be under 250 characters!")]
  public string Description { get; set; } = string.Empty;

  [Required(ErrorMessage = "Recipe must have instructions")]
  public string Instructions { get; set; } = string.Empty;
  [Required]
  public int UserId { get; set; }
  public User? User { get; set; }
  public List<RecipeIngredient> Ingredients { get; set; } = new();
  public List<SavedRecipe> SavedByUsers { get; set; } = new();

  public IEnumerable<string> GetParsedInstructions()
  {
    if (string.IsNullOrWhiteSpace(Instructions)) yield break;
    foreach (var instruction in Instructions.Split(';'))
    {
      var trimmed = instruction.Trim();
      if (!string.IsNullOrEmpty(trimmed))
      {
        yield return trimmed;
      }
    }
  }
}
