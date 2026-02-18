using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhotoGallery.Application.DTOs.Albums;
using PhotoGallery.Application.Interfaces;

namespace PhotoGallery.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AlbumsController : ControllerBase
{
    private readonly IAlbumService _albumService;

    public AlbumsController(IAlbumService albumService)
    {
        _albumService = albumService;
    }

    /// <summary>
    /// Get all albums with pagination (5 per page). Available to everyone.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1)
    {
        var result = await _albumService.GetAllAlbumsAsync(page, 5);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var album = await _albumService.GetAlbumByIdAsync(id);
        if (album is null) return NotFound();
        return Ok(album);
    }

    /// <summary>
    /// Get current user's albums. Auth required.
    /// </summary>
    [Authorize]
    [HttpGet("my")]
    public async Task<IActionResult> GetMyAlbums([FromQuery] int page = 1)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var result = await _albumService.GetUserAlbumsAsync(userId, page, 5);
        return Ok(result);
    }

    /// <summary>
    /// Create a new album. Auth required.
    /// </summary>
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAlbumRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var album = await _albumService.CreateAlbumAsync(userId, request);
        return CreatedAtAction(nameof(GetAll), new { id = album.Id }, album);
    }

    /// <summary>
    /// Delete album. Owner can delete own, Admin can delete any.
    /// </summary>
    [Authorize]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var isAdmin = User.IsInRole("Admin");

        var deleted = await _albumService.DeleteAlbumAsync(id, userId, isAdmin);
        if (!deleted) return NotFound();

        return NoContent();
    }
}
