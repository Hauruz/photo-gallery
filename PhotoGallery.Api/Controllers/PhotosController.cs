using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhotoGallery.Application.Interfaces;

namespace PhotoGallery.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PhotosController : ControllerBase
{
    private readonly IPhotoService _photoService;

    public PhotosController(IPhotoService photoService)
    {
        _photoService = photoService;
    }

    /// <summary>
    /// Get photos in an album with pagination (5 per page). Available to everyone.
    /// </summary>
    [HttpGet("album/{albumId:guid}")]
    public async Task<IActionResult> GetByAlbum(Guid albumId, [FromQuery] int page = 1)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var result = await _photoService.GetPhotosByAlbumAsync(albumId, page, 5, currentUserId);
        return Ok(result);
    }

    /// <summary>
    /// Upload a photo to an album. Auth required.
    /// </summary>
    [Authorize]
    [HttpPost("album/{albumId:guid}")]
    public async Task<IActionResult> Upload(Guid albumId, IFormFile file)
    {
        if (file is null || file.Length == 0)
            return BadRequest(new { Error = "File is required." });

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var isAdmin = User.IsInRole("Admin");

        await using var stream = file.OpenReadStream();
        var photo = await _photoService.UploadPhotoAsync(albumId, userId, isAdmin, stream, file.FileName);
        if (photo is null)
            return Forbid();

        return CreatedAtAction(nameof(GetByAlbum), new { albumId }, photo);
    }

    /// <summary>
    /// Delete a photo. Owner can delete own, Admin can delete any.
    /// </summary>
    [Authorize]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var isAdmin = User.IsInRole("Admin");

        var deleted = await _photoService.DeletePhotoAsync(id, userId, isAdmin);
        if (!deleted) return NotFound();

        return NoContent();
    }

    /// <summary>
    /// Get full-size image. Available to everyone.
    /// </summary>
    [HttpGet("{id:guid}/full")]
    public async Task<IActionResult> GetFull(Guid id)
    {
        var result = await _photoService.GetFullImageAsync(id);
        if (result is null) return NotFound();

        return File(result.Value.Data, result.Value.ContentType);
    }

    /// <summary>
    /// Get thumbnail image. Available to everyone.
    /// </summary>
    [HttpGet("{id:guid}/thumbnail")]
    public async Task<IActionResult> GetThumbnail(Guid id)
    {
        var result = await _photoService.GetThumbnailAsync(id);
        if (result is null) return NotFound();

        return File(result.Value.Data, result.Value.ContentType);
    }
}
