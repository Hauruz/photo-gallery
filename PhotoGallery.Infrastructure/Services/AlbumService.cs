using Microsoft.EntityFrameworkCore;
using PhotoGallery.Application.DTOs;
using PhotoGallery.Application.DTOs.Albums;
using PhotoGallery.Application.Interfaces;
using PhotoGallery.Domain.Entities;
using PhotoGallery.Infrastructure.Persistence;

namespace PhotoGallery.Infrastructure.Services;

public class AlbumService : IAlbumService
{
    private readonly AppDbContext _db;

    public AlbumService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResult<AlbumDto>> GetAllAlbumsAsync(int page, int pageSize)
    {
        var query = _db.Albums
            .OrderByDescending(a => a.CreatedAt)
            .AsQueryable();

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new AlbumDto
            {
                Id = a.Id,
                Title = a.Title,
                OwnerId = a.OwnerId,
                CreatedAt = a.CreatedAt,
                PhotoCount = a.Photos.Count,
                CoverThumbnailUrl = a.Photos
                    .OrderBy(p => p.CreatedAt)
                    .Select(p => $"/api/photos/{p.Id}/thumbnail")
                    .FirstOrDefault()
            })
            .ToListAsync();

        return new PagedResult<AlbumDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<AlbumDto?> GetAlbumByIdAsync(Guid albumId)
    {
        return await _db.Albums
            .Where(a => a.Id == albumId)
            .Select(a => new AlbumDto
            {
                Id = a.Id,
                Title = a.Title,
                OwnerId = a.OwnerId,
                CreatedAt = a.CreatedAt,
                PhotoCount = a.Photos.Count,
                CoverThumbnailUrl = a.Photos
                    .OrderBy(p => p.CreatedAt)
                    .Select(p => $"/api/photos/{p.Id}/thumbnail")
                    .FirstOrDefault()
            })
            .FirstOrDefaultAsync();
    }

    public async Task<PagedResult<AlbumDto>> GetUserAlbumsAsync(string userId, int page, int pageSize)
    {
        var query = _db.Albums
            .Where(a => a.OwnerId == userId)
            .OrderByDescending(a => a.CreatedAt);

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new AlbumDto
            {
                Id = a.Id,
                Title = a.Title,
                OwnerId = a.OwnerId,
                CreatedAt = a.CreatedAt,
                PhotoCount = a.Photos.Count,
                CoverThumbnailUrl = a.Photos
                    .OrderBy(p => p.CreatedAt)
                    .Select(p => $"/api/photos/{p.Id}/thumbnail")
                    .FirstOrDefault()
            })
            .ToListAsync();

        return new PagedResult<AlbumDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<AlbumDto> CreateAlbumAsync(string userId, CreateAlbumRequest request)
    {
        var album = new Album
        {
            Title = request.Title,
            OwnerId = userId
        };

        _db.Albums.Add(album);
        await _db.SaveChangesAsync();

        return new AlbumDto
        {
            Id = album.Id,
            Title = album.Title,
            OwnerId = album.OwnerId,
            CreatedAt = album.CreatedAt,
            PhotoCount = 0,
            CoverThumbnailUrl = null
        };
    }

    public async Task<bool> DeleteAlbumAsync(Guid albumId, string userId, bool isAdmin)
    {
        var album = await _db.Albums.FindAsync(albumId);
        if (album is null) return false;

        if (!isAdmin && album.OwnerId != userId)
            return false;

        _db.Albums.Remove(album);
        await _db.SaveChangesAsync();
        return true;
    }
}
