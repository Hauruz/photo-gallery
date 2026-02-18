using System.ComponentModel.DataAnnotations;

namespace PhotoGallery.Application.DTOs.Auth;

public class RegisterRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;

    [Required]
    [MinLength(4)]
    public string Password { get; set; } = null!;
}
