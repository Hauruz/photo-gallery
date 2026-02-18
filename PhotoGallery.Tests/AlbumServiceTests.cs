using PhotoGallery.Application.DTOs.Albums;
using PhotoGallery.Domain.Entities;
using PhotoGallery.Infrastructure.Services;
using Xunit;

namespace PhotoGallery.Tests;

public class AlbumServiceTests
{
    [Fact]
    public async Task GetAllAlbumsAsync_ReturnsPagedResult()
    {
        using var db = TestDbContextFactory.Create();
        var service = new AlbumService(db);

        for (int i = 0; i < 7; i++)
        {
            db.Albums.Add(new Album { Title = $"Album {i}", OwnerId = "user1" });
        }
        await db.SaveChangesAsync();

        var page1 = await service.GetAllAlbumsAsync(1, 5);

        Assert.Equal(7, page1.TotalCount);
        Assert.Equal(5, page1.Items.Count);
        Assert.Equal(1, page1.Page);

        var page2 = await service.GetAllAlbumsAsync(2, 5);
        Assert.Equal(2, page2.Items.Count);
    }

    [Fact]
    public async Task GetAlbumByIdAsync_ExistingAlbum_ReturnsDto()
    {
        using var db = TestDbContextFactory.Create();
        var service = new AlbumService(db);

        var album = new Album { Title = "Test Album", OwnerId = "user1" };
        db.Albums.Add(album);
        await db.SaveChangesAsync();

        var result = await service.GetAlbumByIdAsync(album.Id);

        Assert.NotNull(result);
        Assert.Equal("Test Album", result!.Title);
        Assert.Equal("user1", result.OwnerId);
    }

    [Fact]
    public async Task GetAlbumByIdAsync_NonExisting_ReturnsNull()
    {
        using var db = TestDbContextFactory.Create();
        var service = new AlbumService(db);

        var result = await service.GetAlbumByIdAsync(Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public async Task GetUserAlbumsAsync_ReturnsOnlyUserAlbums()
    {
        using var db = TestDbContextFactory.Create();
        var service = new AlbumService(db);

        db.Albums.Add(new Album { Title = "User1 Album", OwnerId = "user1" });
        db.Albums.Add(new Album { Title = "User2 Album", OwnerId = "user2" });
        db.Albums.Add(new Album { Title = "User1 Album 2", OwnerId = "user1" });
        await db.SaveChangesAsync();

        var result = await service.GetUserAlbumsAsync("user1", 1, 10);

        Assert.Equal(2, result.TotalCount);
        Assert.All(result.Items, a => Assert.Equal("user1", a.OwnerId));
    }

    [Fact]
    public async Task CreateAlbumAsync_CreatesAndReturnsDto()
    {
        using var db = TestDbContextFactory.Create();
        var service = new AlbumService(db);

        var result = await service.CreateAlbumAsync("user1", new CreateAlbumRequest { Title = "New Album" });

        Assert.Equal("New Album", result.Title);
        Assert.Equal("user1", result.OwnerId);
        Assert.Equal(0, result.PhotoCount);
        Assert.Single(db.Albums);
    }

    [Fact]
    public async Task DeleteAlbumAsync_OwnerCanDelete()
    {
        using var db = TestDbContextFactory.Create();
        var service = new AlbumService(db);

        var album = new Album { Title = "To Delete", OwnerId = "user1" };
        db.Albums.Add(album);
        await db.SaveChangesAsync();

        var deleted = await service.DeleteAlbumAsync(album.Id, "user1", false);

        Assert.True(deleted);
        Assert.Empty(db.Albums);
    }

    [Fact]
    public async Task DeleteAlbumAsync_NonOwnerCannotDelete()
    {
        using var db = TestDbContextFactory.Create();
        var service = new AlbumService(db);

        var album = new Album { Title = "Not Yours", OwnerId = "user1" };
        db.Albums.Add(album);
        await db.SaveChangesAsync();

        var deleted = await service.DeleteAlbumAsync(album.Id, "user2", false);

        Assert.False(deleted);
        Assert.Single(db.Albums);
    }

    [Fact]
    public async Task DeleteAlbumAsync_AdminCanDeleteAnyAlbum()
    {
        using var db = TestDbContextFactory.Create();
        var service = new AlbumService(db);

        var album = new Album { Title = "Admin Delete", OwnerId = "user1" };
        db.Albums.Add(album);
        await db.SaveChangesAsync();

        var deleted = await service.DeleteAlbumAsync(album.Id, "admin-id", true);

        Assert.True(deleted);
        Assert.Empty(db.Albums);
    }

    [Fact]
    public async Task DeleteAlbumAsync_NonExistingAlbum_ReturnsFalse()
    {
        using var db = TestDbContextFactory.Create();
        var service = new AlbumService(db);

        var deleted = await service.DeleteAlbumAsync(Guid.NewGuid(), "user1", false);

        Assert.False(deleted);
    }
}
