namespace PhotoGallery.Application.DTOs.Albums;

public class AlbumDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
    public string OwnerId { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public string? CoverThumbnailUrl { get; set; }
    public int PhotoCount { get; set; }
}
