using Microsoft.EntityFrameworkCore;
using PhotoGallery.Application.Interfaces;
using PhotoGallery.Domain.Entities;
using PhotoGallery.Domain.Enums;
using PhotoGallery.Infrastructure.Persistence;

namespace PhotoGallery.Infrastructure.Services;

public class ReactionService : IReactionService
{
    private readonly AppDbContext _db;

    public ReactionService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<(int Likes, int Dislikes, string? UserReaction)> ToggleReactionAsync(
        Guid photoId, string userId, ReactionType type)
    {
        var existing = await _db.PhotoReactions
            .FirstOrDefaultAsync(r => r.PhotoId == photoId && r.UserId == userId);

        if (existing is not null)
        {
            if (existing.Type == type)
            {
                // Same reaction — remove it (toggle off)
                _db.PhotoReactions.Remove(existing);
            }
            else
            {
                // Different reaction — switch
                existing.Type = type;
            }
        }
        else
        {
            // New reaction
            _db.PhotoReactions.Add(new PhotoReaction
            {
                PhotoId = photoId,
                UserId = userId,
                Type = type
            });
        }

        await _db.SaveChangesAsync();

        var likes = await _db.PhotoReactions
            .CountAsync(r => r.PhotoId == photoId && r.Type == ReactionType.Like);
        var dislikes = await _db.PhotoReactions
            .CountAsync(r => r.PhotoId == photoId && r.Type == ReactionType.Dislike);

        var userReaction = await _db.PhotoReactions
            .Where(r => r.PhotoId == photoId && r.UserId == userId)
            .Select(r => r.Type == ReactionType.Like ? "Like" : "Dislike")
            .FirstOrDefaultAsync();

        return (likes, dislikes, userReaction);
    }
}
