using System.ComponentModel.DataAnnotations;

namespace PhotoGallery.Domain.Entities;

public class Album
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required, MaxLength (200)]
    public string Title { get; set; } = null!;

    [Required]
    public string OwnerId { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Photo> Photos { get; set; } = new List<Photo>();
}

