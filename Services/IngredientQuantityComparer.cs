using System.Globalization;

namespace Cauldron.Services;

public static class IngredientQuantityComparer
{
  private readonly record struct ParsedQuantity(decimal Amount, string Dimension, decimal ToBaseUnit);

  public static bool? HasEnough(string? requiredQuantity, IEnumerable<string> availableQuantities)
  {
    if (!TryParse(requiredQuantity, out var required))
    {
      return null;
    }

    var totalAvailable = 0m;
    var foundQuantity = false;
    foreach (var quantity in availableQuantities)
    {
      foundQuantity = true;
      if (!TryParse(quantity, out var available) || available.Dimension != required.Dimension)
      {
        return null;
      }

      totalAvailable += available.Amount * available.ToBaseUnit;
    }

    if (!foundQuantity)
    {
      return null;
    }

    return totalAvailable >= required.Amount * required.ToBaseUnit;
  }

  private static bool TryParse(string? quantity, out ParsedQuantity parsed)
  {
    parsed = default;
    if (string.IsNullOrWhiteSpace(quantity))
    {
      return false;
    }

    var parts = quantity.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    if (!TryParseAmount(parts, out var amount, out var amountPartCount))
    {
      return false;
    }

    var unit = string.Join(" ", parts.Skip(amountPartCount)).ToLowerInvariant();
    if (!TryGetUnit(unit, out var dimension, out var conversion))
    {
      return false;
    }

    parsed = new ParsedQuantity(amount, dimension, conversion);
    return true;
  }

  private static bool TryParseAmount(string[] parts, out decimal amount, out int consumedParts)
  {
    amount = 0;
    consumedParts = 0;
    if (parts.Length == 0)
    {
      return false;
    }

    if (TryParseFraction(parts[0], out amount))
    {
      consumedParts = 1;
      return true;
    }

    if (!decimal.TryParse(parts[0], NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out amount))
    {
      return false;
    }

    consumedParts = 1;
    if (parts.Length > 1 && TryParseFraction(parts[1], out var fractionalAmount))
    {
      amount += fractionalAmount;
      consumedParts = 2;
    }

    return true;
  }

  private static bool TryParseFraction(string value, out decimal amount)
  {
    amount = 0;
    var fractionParts = value.Split('/');
    if (fractionParts.Length != 2
        || !int.TryParse(fractionParts[0], NumberStyles.None, CultureInfo.InvariantCulture, out var numerator)
        || !int.TryParse(fractionParts[1], NumberStyles.None, CultureInfo.InvariantCulture, out var denominator)
        || denominator == 0)
    {
      return false;
    }

    amount = (decimal)numerator / denominator;
    return true;
  }

  private static bool TryGetUnit(string unit, out string dimension, out decimal conversion)
  {
    switch (unit)
    {
      case "":
        dimension = "unitless";
        conversion = 1;
        return true;
      case "g":
      case "gram":
      case "grams":
        dimension = "mass";
        conversion = 1;
        return true;
      case "kg":
      case "kilogram":
      case "kilograms":
        dimension = "mass";
        conversion = 1000;
        return true;
      case "oz":
      case "ounce":
      case "ounces":
        dimension = "mass";
        conversion = 28.349523125m;
        return true;
      case "lb":
      case "lbs":
      case "pound":
      case "pounds":
        dimension = "mass";
        conversion = 453.59237m;
        return true;
      case "ml":
      case "milliliter":
      case "milliliters":
      case "millilitre":
      case "millilitres":
        dimension = "volume";
        conversion = 1;
        return true;
      case "l":
      case "liter":
      case "liters":
      case "litre":
      case "litres":
        dimension = "volume";
        conversion = 1000;
        return true;
      case "fl oz":
      case "fluid ounce":
      case "fluid ounces":
        dimension = "volume";
        conversion = 29.5735295625m;
        return true;
      case "tsp":
      case "teaspoon":
      case "teaspoons":
        dimension = "volume";
        conversion = 4.92892159375m;
        return true;
      case "tbsp":
      case "tablespoon":
      case "tablespoons":
        dimension = "volume";
        conversion = 14.78676478125m;
        return true;
      case "cup":
      case "cups":
        dimension = "volume";
        conversion = 236.5882365m;
        return true;
      case "whole":
      case "clove":
      case "cloves":
      case "slice":
      case "slices":
      case "can":
      case "cans":
      case "pinch":
      case "pinches":
      case "head":
      case "heads":
      case "leaf":
      case "leaves":
        dimension = $"count:{NormalizeCountUnit(unit)}";
        conversion = 1;
        return true;
      default:
        dimension = string.Empty;
        conversion = 0;
        return false;
    }
  }

  private static string NormalizeCountUnit(string unit) => unit switch
  {
    "cloves" => "clove",
    "slices" => "slice",
    "cans" => "can",
    "pinches" => "pinch",
    "heads" => "head",
    "leaves" => "leaf",
    _ => unit
  };
}
