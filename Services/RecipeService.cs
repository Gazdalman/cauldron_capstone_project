using Cauldron.Data;
using Cauldron.Models;
using Cauldron.Models.DTOs;
using Cauldron.Models.ResultPatterns;
using Cauldron.State;
using Microsoft.EntityFrameworkCore;
namespace Cauldron.Services;

public class RecipeService
{
  private readonly AppDbContext _context;
  private readonly UserSessionState _userSessionState;

  public RecipeService(AppDbContext context, UserSessionState userSessionState)
  {
    _context = context;
    _userSessionState = userSessionState;
  }

  public async Task<List<Recipe>> GetAllRecipesAsync()
  {
    var recipes = await _context.Recipes
      .Include(r => r.User)
      .Include(ri => ri.Ingredients).ToListAsync();
    return recipes;
  }

  public async Task<Recipe> GetRecipeByIdAsync(int id)
  {
    var recipe = await _context.Recipes
      .Include(r => r.User)
      .Include(r => r.Ingredients)
          .FirstAsync(r => r.Id == id);
    return recipe;
  }

  public async Task<Recipe?> GetCurrentUserRecipeByIdAsync(int recipeId)
  {
    int userId = _userSessionState.CurrentUserId
      ?? throw new InvalidOperationException("A signed-in user is required to edit recipes.");

    return await _context.Recipes
      .Include(recipe => recipe.Ingredients)
      .FirstOrDefaultAsync(recipe => recipe.Id == recipeId && recipe.UserId == userId);
  }

  public async Task<bool> UpdateCurrentUserRecipeAsync(
    int recipeId,
    RecipeCreationDto dto,
    IReadOnlyCollection<IngredientDto> ingredients)
  {
    int userId = _userSessionState.CurrentUserId
      ?? throw new InvalidOperationException("A signed-in user is required to edit recipes.");

    var recipe = await _context.Recipes
      .Include(existingRecipe => existingRecipe.Ingredients)
      .FirstOrDefaultAsync(existingRecipe => existingRecipe.Id == recipeId && existingRecipe.UserId == userId);

    if (recipe is null)
    {
      return false;
    }

    recipe.Title = dto.Title;
    recipe.Description = dto.Description ?? string.Empty;
    recipe.Instructions = dto.Instructions;
    recipe.ImageUrl = dto.ImageUrl;

    _context.RecipeIngredients.RemoveRange(recipe.Ingredients);
    recipe.Ingredients = ingredients.Select(ingredient => new RecipeIngredient
    {
      RecipeId = recipe.Id,
      Ingredient = ingredient.Ingredient,
      Quantity = ingredient.Quantity
    }).ToList();

    await _context.SaveChangesAsync();
    return true;
  }

  public async Task<List<Recipe>> GetCurrentUserRecipesAsync()
  {
    int userId = _userSessionState.CurrentUserId
      ?? throw new InvalidOperationException("A signed-in user is required to view your recipes.");

    return await _context.Recipes
      .Where(recipe => recipe.UserId == userId)
      .OrderBy(recipe => recipe.Title)
      .ToListAsync();
  }

  public async Task<bool> ReassignCurrentUserRecipeToPlaceholderAsync(int recipeId)
  {
    const int placeholderUserId = 0;
    int userId = _userSessionState.CurrentUserId
      ?? throw new InvalidOperationException("A signed-in user is required to delete your recipes.");

    var recipe = await _context.Recipes
      .FirstOrDefaultAsync(recipe => recipe.Id == recipeId && recipe.UserId == userId);

    if (recipe is null)
    {
      return false;
    }

    if (!await _context.Users.AnyAsync(user => user.Id == placeholderUserId))
    {
      throw new InvalidOperationException("The placeholder profile with user ID 0 does not exist.");
    }

    recipe.UserId = placeholderUserId;
    await _context.SaveChangesAsync();
    return true;
  }

  public async Task<int> CreateRecipeAsync(RecipeCreationDto dto)
  {
    int userId = _userSessionState.CurrentUserId
      ?? throw new InvalidOperationException("A signed-in user is required to create a recipe.");

    Recipe recipe = new()
    {
      Title = dto.Title,
      Description = dto.Description ?? string.Empty,
      Instructions = dto.Instructions,
      ImageUrl = dto.ImageUrl,
      UserId = userId
    };

    _context.Recipes.Add(recipe);
    await _context.SaveChangesAsync();

    return recipe.Id;
  }

  public async Task<int> CreateIngredientAsync(IngredientDto dto, int recipeId)
  {
    RecipeIngredient ingredient = new()
    {
      Ingredient = dto.Ingredient,
      Quantity = dto.Quantity,
      RecipeId = recipeId
    };

    _context.RecipeIngredients.Add(ingredient);
    await _context.SaveChangesAsync();

    return ingredient.Id;
  }

  public async Task<bool> IsRecipeSavedAsync(int recipeId)
  {
    int userId = _userSessionState.CurrentUserId
      ?? throw new InvalidOperationException("A signed-in user is required to check saved recipes.");

    return await _context.SavedRecipes
      .AnyAsync(saved => saved.UserId == userId && saved.RecipeId == recipeId);
  }

  public async Task<List<Recipe>> GetSavedRecipesAsync()
  {
    int userId = _userSessionState.CurrentUserId
      ?? throw new InvalidOperationException("A signed-in user is required to view saved recipes.");

    return await _context.SavedRecipes
      .Where(saved => saved.UserId == userId)
      .Include(saved => saved.Recipe)
        .ThenInclude(recipe => recipe.User)
      .Include(saved => saved.Recipe)
        .ThenInclude(recipe => recipe.Ingredients)
      .Select(saved => saved.Recipe)
      .ToListAsync();
  }

  public async Task<HashSet<int>> GetSavedRecipeIdsAsync()
  {
    int userId = _userSessionState.CurrentUserId
      ?? throw new InvalidOperationException("A signed-in user is required to view saved recipes.");

    var recipeIds = await _context.SavedRecipes
      .Where(saved => saved.UserId == userId)
      .Select(saved => saved.RecipeId)
      .ToListAsync();

    return recipeIds.ToHashSet();
  }

  public async Task<bool> SaveRecipeAsync(int recipeId)
  {
    int userId = _userSessionState.CurrentUserId
      ?? throw new InvalidOperationException("A signed-in user is required to save a recipe.");

    if (!await _context.Recipes.AnyAsync(recipe => recipe.Id == recipeId))
    {
      return false;
    }

    if (await _context.SavedRecipes.AnyAsync(saved => saved.UserId == userId && saved.RecipeId == recipeId))
    {
      return true;
    }

    _context.SavedRecipes.Add(new SavedRecipe
    {
      UserId = userId,
      RecipeId = recipeId
    });
    await _context.SaveChangesAsync();
    return true;
  }

  public async Task<bool> UnsaveRecipeAsync(int recipeId)
  {
    int userId = _userSessionState.CurrentUserId
      ?? throw new InvalidOperationException("A signed-in user is required to unsave a recipe.");

    var savedRecipe = await _context.SavedRecipes
      .FindAsync(userId, recipeId);

    if (savedRecipe is null)
    {
      return false;
    }

    _context.SavedRecipes.Remove(savedRecipe);
    await _context.SaveChangesAsync();
    return true;
  }
}
