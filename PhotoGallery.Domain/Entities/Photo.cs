using System.ComponentModel.DataAnnotations;

namespace PhotoGallery.Domain.Entities;

public class Photo
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid AlbumId { get; set; }

    public Album Album { get; set; } = null!;


    [Required]
    public string UploaderId { get; set; } = null!;

    [Required, MaxLength(260)]
    public string FileName { get; set; } = null!;

    [Required, MaxLength(500)]
    public string StoragePath { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<PhotoReaction> Reactions { get; set; } = new List<PhotoReaction>();
}
