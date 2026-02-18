using PhotoGallery.Domain.Enums;

namespace PhotoGallery.Application.Interfaces;

public interface IReactionService
{
    Task<(int Likes, int Dislikes, string? UserReaction)> ToggleReactionAsync(Guid photoId, string userId, ReactionType type);
}
