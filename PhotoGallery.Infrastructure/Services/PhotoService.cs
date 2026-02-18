using Microsoft.EntityFrameworkCore;
using PhotoGallery.Application.DTOs;
using PhotoGallery.Application.DTOs.Photos;
using PhotoGallery.Application.Interfaces;
using PhotoGallery.Domain.Entities;
using PhotoGallery.Domain.Enums;
using PhotoGallery.Infrastructure.Persistence;

namespace PhotoGallery.Infrastructure.Services;

public class PhotoService : IPhotoService
{
    private readonly AppDbContext _db;
    private readonly string _uploadRoot;

    public PhotoService(AppDbContext db)
    {
        _db = db;
        _uploadRoot = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
        Directory.CreateDirectory(Path.Combine(_uploadRoot, "originals"));
        Directory.CreateDirectory(Path.Combine(_uploadRoot, "thumbnails"));
    }

    public async Task<PagedResult<PhotoDto>> GetPhotosByAlbumAsync(Guid albumId, int page, int pageSize, string? currentUserId)
    {
        var query = _db.Photos
            .Where(p => p.AlbumId == albumId)
            .OrderBy(p => p.CreatedAt);

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new PhotoDto
            {
                Id = p.Id,
                AlbumId = p.AlbumId,
                UploaderId = p.UploaderId,
                FileName = p.FileName,
                ThumbnailUrl = $"/api/photos/{p.Id}/thumbnail",
                FullImageUrl = $"/api/photos/{p.Id}/full",
                CreatedAt = p.CreatedAt,
                LikeCount = p.Reactions.Count(r => r.Type == ReactionType.Like),
                DislikeCount = p.Reactions.Count(r => r.Type == ReactionType.Dislike),
                CurrentUserReaction = currentUserId != null
                    ? p.Reactions
                        .Where(r => r.UserId == currentUserId)
                        .Select(r => r.Type == ReactionType.Like ? "Like" : "Dislike")
                        .FirstOrDefault()
                    : null
            })
            .ToListAsync();

        return new PagedResult<PhotoDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<PhotoDto?> UploadPhotoAsync(Guid albumId, string uploaderId, bool isAdmin, Stream fileStream, string fileName)
    {
        var album = await _db.Albums.FindAsync(albumId);
        if (album is null) return null;

        if (album.OwnerId != uploaderId && !isAdmin)
            return null;

        var ext = Path.GetExtension(fileName).ToLowerInvariant();
        var storedName = $"{Guid.NewGuid()}{ext}";

        var originalPath = Path.Combine(_uploadRoot, "originals", storedName);
        await using (var fs = new FileStream(originalPath, FileMode.Create))
        {
            await fileStream.CopyToAsync(fs);
        }

        var thumbnailPath = Path.Combine(_uploadRoot, "thumbnails", storedName);
        GenerateThumbnail(originalPath, thumbnailPath);

        var photo = new Photo
        {
            AlbumId = albumId,
            UploaderId = uploaderId,
            FileName = fileName,
            StoragePath = storedName
        };

        _db.Photos.Add(photo);
        await _db.SaveChangesAsync();

        return new PhotoDto
        {
            Id = photo.Id,
            AlbumId = photo.AlbumId,
            UploaderId = photo.UploaderId,
            FileName = photo.FileName,
            ThumbnailUrl = $"/api/photos/{photo.Id}/thumbnail",
            FullImageUrl = $"/api/photos/{photo.Id}/full",
            CreatedAt = photo.CreatedAt,
            LikeCount = 0,
            DislikeCount = 0
        };
    }

    public async Task<bool> DeletePhotoAsync(Guid photoId, string userId, bool isAdmin)
    {
        var photo = await _db.Photos.FindAsync(photoId);
        if (photo is null) return false;

        if (!isAdmin && photo.UploaderId != userId)
            return false;

        var originalPath = Path.Combine(_uploadRoot, "originals", photo.StoragePath);
        var thumbnailPath = Path.Combine(_uploadRoot, "thumbnails", photo.StoragePath);

        if (File.Exists(originalPath)) File.Delete(originalPath);
        if (File.Exists(thumbnailPath)) File.Delete(thumbnailPath);

        _db.Photos.Remove(photo);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<(byte[] Data, string ContentType)?> GetFullImageAsync(Guid photoId)
    {
        var photo = await _db.Photos.FindAsync(photoId);
        if (photo is null) return null;

        var path = Path.Combine(_uploadRoot, "originals", photo.StoragePath);
        if (!File.Exists(path)) return null;

        var data = await File.ReadAllBytesAsync(path);
        return (data, GetContentType(photo.StoragePath));
    }

    public async Task<(byte[] Data, string ContentType)?> GetThumbnailAsync(Guid photoId)
    {
        var photo = await _db.Photos.FindAsync(photoId);
        if (photo is null) return null;

        var path = Path.Combine(_uploadRoot, "thumbnails", photo.StoragePath);
        if (!File.Exists(path)) return null;

        var data = await File.ReadAllBytesAsync(path);
        return (data, GetContentType(photo.StoragePath));
    }

    private static void GenerateThumbnail(string sourcePath, string destPath)
    {
        // Simple copy-based thumbnail for now.
        // For real thumbnails, add SixLabors.ImageSharp and resize to ~200px.
        File.Copy(sourcePath, destPath, overwrite: true);
    }

    private static string GetContentType(string fileName)
    {
        var ext = Path.GetExtension(fileName).ToLowerInvariant();
        return ext switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".gif" => "image/gif",
            ".webp" => "image/webp",
            _ => "application/octet-stream"
        };
    }
}
