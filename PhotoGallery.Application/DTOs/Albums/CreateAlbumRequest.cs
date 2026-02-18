using System.ComponentModel.DataAnnotations;

namespace PhotoGallery.Application.DTOs.Albums;

public class CreateAlbumRequest
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = null!;
}
