using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhotoGallery.Application.Interfaces;
using PhotoGallery.Domain.Enums;

namespace PhotoGallery.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReactionsController : ControllerBase
{
    private readonly IReactionService _reactionService;

    public ReactionsController(IReactionService reactionService)
    {
        _reactionService = reactionService;
    }

    /// <summary>
    /// Toggle like/dislike on a photo. Auth required.
    /// </summary>
    [Authorize]
    [HttpPost("{photoId:guid}")]
    public async Task<IActionResult> Toggle(Guid photoId, [FromQuery] ReactionType type)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var (likes, dislikes, userReaction) = await _reactionService.ToggleReactionAsync(photoId, userId, type);

        return Ok(new
        {
            Likes = likes,
            Dislikes = dislikes,
            UserReaction = userReaction
        });
    }
}
