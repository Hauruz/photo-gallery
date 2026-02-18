using PhotoGallery.Application.DTOs;
using PhotoGallery.Application.DTOs.Photos;

namespace PhotoGallery.Application.Interfaces;

public interface IPhotoService
{
    Task<PagedResult<PhotoDto>> GetPhotosByAlbumAsync(Guid albumId, int page, int pageSize, string? currentUserId);
    Task<PhotoDto?> UploadPhotoAsync(Guid albumId, string uploaderId, bool isAdmin, Stream fileStream, string fileName);
    Task<bool> DeletePhotoAsync(Guid photoId, string userId, bool isAdmin);
    Task<(byte[] Data, string ContentType)?> GetFullImageAsync(Guid photoId);
    Task<(byte[] Data, string ContentType)?> GetThumbnailAsync(Guid photoId);
}
