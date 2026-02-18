using PhotoGallery.Application.DTOs;
using PhotoGallery.Application.DTOs.Albums;

namespace PhotoGallery.Application.Interfaces;

public interface IAlbumService
{
    Task<PagedResult<AlbumDto>> GetAllAlbumsAsync(int page, int pageSize);
    Task<AlbumDto?> GetAlbumByIdAsync(Guid albumId);
    Task<PagedResult<AlbumDto>> GetUserAlbumsAsync(string userId, int page, int pageSize);
    Task<AlbumDto> CreateAlbumAsync(string userId, CreateAlbumRequest request);
    Task<bool> DeleteAlbumAsync(Guid albumId, string userId, bool isAdmin);
}
