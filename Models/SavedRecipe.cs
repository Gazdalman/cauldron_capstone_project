namespace Cauldron.Models;

public class SavedRecipe
{
  public int RecipeId { get; set; }
  public Recipe Recipe { get; set; } = null!;

  public int UserId { get; set; }
  public User User { get; set; } = null!;
}
