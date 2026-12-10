using System.ComponentModel.DataAnnotations;

namespace Cauldron.Models.DTOs;

public class UpdateUserDto
{
  [Required(ErrorMessage = "Display name is required.")]
  [StringLength(50, ErrorMessage = "Display name must be 50 characters or fewer.")]
  public string? DisplayName {get; set; }

  [Required(ErrorMessage = "Email is required.")]
  [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
  public string? Email { get; set; }
}
