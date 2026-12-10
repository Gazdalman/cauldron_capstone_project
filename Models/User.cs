using Microsoft.AspNetCore.Identity;

namespace Cauldron.Models;

public class User : IdentityUser
{
  public int Id {set; get; }
  public string DisplayName { get; set; } = string.Empty;
  public List<Recipe> Recipes { get; set; } = new();
  public Pantry? Pantry {get; set; } = new();
  public List<SavedRecipe> SavedRecipes { get; set; } = new();
}
