namespace PhotoGallery.Application.DTOs.Photos;

public class PhotoDto
{
    public Guid Id { get; set; }
    public Guid AlbumId { get; set; }
    public string UploaderId { get; set; } = null!;
    public string FileName { get; set; } = null!;
    public string ThumbnailUrl { get; set; } = null!;
    public string FullImageUrl { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public int LikeCount { get; set; }
    public int DislikeCount { get; set; }
    public string? CurrentUserReaction { get; set; }
}
