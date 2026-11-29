using Cauldron.Data;
using Cauldron.Models;
using Cauldron.Models.DTOs;
using Cauldron.State;
using Microsoft.EntityFrameworkCore;

namespace Cauldron.Services;

public class PantryService
{

  private readonly AppDbContext _context;
  private readonly UserSessionState _userSessionState;

  public PantryService(AppDbContext context, UserSessionState userSessionState)
  {
    _context = context;
    _userSessionState = userSessionState;
  }


  public async Task<Pantry> CreatePantry(int userId)
  {
    // Pantry pantry = await _context.Pantries
    //   .Include(p => p.PantryIngredients)
    //   .FirstOrDefaultAsync(p => p.UserId == userId);

    // if (pantry is not null)
    // {
    //   return pantry;
    // }

    Pantry pantry = new Pantry
    {
      UserId = userId
    };

    _context.Pantries.Add(pantry);
    await _context.SaveChangesAsync();
    return pantry;
  }

  public async Task<Pantry?> GetUserPantryAsync(int userId)
  {
    return await _context.Pantries
      .Include(p => p.PantryIngredients)
      .FirstOrDefaultAsync(p => p.UserId == userId);
  }

  public async Task<List<PantryIngredient>?> AddIngredientsAsync(int userId, IReadOnlyCollection<IngredientDto> dtos)
  {
    var pantry = await _context.Pantries.FirstOrDefaultAsync(p => p.UserId == userId);

    if (pantry is null)
    {
      return null;
    }

    var ingredients = dtos.Select(dto => new PantryIngredient
      {
        Ingredient = dto.Ingredient.Trim(),
        Quantity = dto.Quantity.Trim(),
        PantryId = pantry.Id
      })
      .ToList();

    _context.PantryIngredients.AddRange(ingredients);
    await _context.SaveChangesAsync();
    return ingredients;
  }

  public async Task<bool> RemoveIngredientAsync(int userId, int pantryIngredientId)
  {
    var item = await _context.PantryIngredients
      .Include(pi => pi.Pantry)
      .FirstOrDefaultAsync(pi => pi.Id == pantryIngredientId && pi.Pantry != null && pi.Pantry.UserId == userId);

    if (item is null)
    {
      return false;
    }

    _context.PantryIngredients.Remove(item);
    await _context.SaveChangesAsync();

    return true;
  }

  public async Task<PantryIngredient?> UpdateIngredientAsync(int userId, int pantryIngredientId, string ingredient, string quantity)
  {
    var item = await _context.PantryIngredients
      .Include(pi => pi.Pantry)
      .FirstOrDefaultAsync(pi => pi.Id == pantryIngredientId && pi.Pantry != null && pi.Pantry.UserId == userId);
  
    if (item is null)
    {
      return null;
    }
  
    item.Ingredient = ingredient.Trim();
    item.Quantity = quantity.Trim();
  
    await _context.SaveChangesAsync();
    return item;
  }
}
