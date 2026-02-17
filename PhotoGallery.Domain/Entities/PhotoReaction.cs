using System.ComponentModel.DataAnnotations;
using PhotoGallery.Domain.Enums;

namespace PhotoGallery.Domain.Entities;

public class PhotoReaction
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid PhotoId { get; set; }
    public Photo Photo { get; set; } = null!;

    public string UserId { get; set; } = null!;

    public ReactionType Type { get; set; } = ReactionType.Like;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
