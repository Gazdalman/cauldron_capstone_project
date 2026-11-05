namespace Cauldron.Models.ResultPatterns;

public class RecipeResults
{
  public bool Succeeded => Errors.Count == 0;
  public Dictionary<string, string> Errors { get; set; } = new();
}
