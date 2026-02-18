using PhotoGallery.Domain.Entities;
using PhotoGallery.Domain.Enums;
using PhotoGallery.Infrastructure.Services;
using Xunit;

namespace PhotoGallery.Tests;

public class ReactionServiceTests
{
    [Fact]
    public async Task ToggleReactionAsync_NewLike_AddsReaction()
    {
        using var db = TestDbContextFactory.Create();
        var service = new ReactionService(db);

        var album = new Album { Title = "A", OwnerId = "user1" };
        db.Albums.Add(album);
        var photo = new Photo { AlbumId = album.Id, UploaderId = "user1", FileName = "test.jpg", StoragePath = "test.jpg" };
        db.Photos.Add(photo);
        await db.SaveChangesAsync();

        var (likes, dislikes, userReaction) = await service.ToggleReactionAsync(photo.Id, "user2", ReactionType.Like);

        Assert.Equal(1, likes);
        Assert.Equal(0, dislikes);
        Assert.Equal("Like", userReaction);
    }

    [Fact]
    public async Task ToggleReactionAsync_SameReactionTwice_RemovesIt()
    {
        using var db = TestDbContextFactory.Create();
        var service = new ReactionService(db);

        var album = new Album { Title = "A", OwnerId = "user1" };
        db.Albums.Add(album);
        var photo = new Photo { AlbumId = album.Id, UploaderId = "user1", FileName = "test.jpg", StoragePath = "test.jpg" };
        db.Photos.Add(photo);
        await db.SaveChangesAsync();

        await service.ToggleReactionAsync(photo.Id, "user2", ReactionType.Like);
        var (likes, dislikes, userReaction) = await service.ToggleReactionAsync(photo.Id, "user2", ReactionType.Like);

        Assert.Equal(0, likes);
        Assert.Equal(0, dislikes);
        Assert.Null(userReaction);
    }

    [Fact]
    public async Task ToggleReactionAsync_SwitchFromLikeToDislike()
    {
        using var db = TestDbContextFactory.Create();
        var service = new ReactionService(db);

        var album = new Album { Title = "A", OwnerId = "user1" };
        db.Albums.Add(album);
        var photo = new Photo { AlbumId = album.Id, UploaderId = "user1", FileName = "test.jpg", StoragePath = "test.jpg" };
        db.Photos.Add(photo);
        await db.SaveChangesAsync();

        await service.ToggleReactionAsync(photo.Id, "user2", ReactionType.Like);
        var (likes, dislikes, userReaction) = await service.ToggleReactionAsync(photo.Id, "user2", ReactionType.Dislike);

        Assert.Equal(0, likes);
        Assert.Equal(1, dislikes);
        Assert.Equal("Dislike", userReaction);
    }

    [Fact]
    public async Task ToggleReactionAsync_MultipleUsersCanReactToSamePhoto()
    {
        using var db = TestDbContextFactory.Create();
        var service = new ReactionService(db);

        var album = new Album { Title = "A", OwnerId = "user1" };
        db.Albums.Add(album);
        var photo = new Photo { AlbumId = album.Id, UploaderId = "user1", FileName = "test.jpg", StoragePath = "test.jpg" };
        db.Photos.Add(photo);
        await db.SaveChangesAsync();

        await service.ToggleReactionAsync(photo.Id, "user1", ReactionType.Like);
        await service.ToggleReactionAsync(photo.Id, "user2", ReactionType.Like);
        var (likes, dislikes, _) = await service.ToggleReactionAsync(photo.Id, "user3", ReactionType.Dislike);

        Assert.Equal(2, likes);
        Assert.Equal(1, dislikes);
    }

    [Fact]
    public async Task ToggleReactionAsync_UserCanReactToDifferentPhotos()
    {
        using var db = TestDbContextFactory.Create();
        var service = new ReactionService(db);

        var album = new Album { Title = "A", OwnerId = "user1" };
        db.Albums.Add(album);
        var photo1 = new Photo { AlbumId = album.Id, UploaderId = "user1", FileName = "1.jpg", StoragePath = "1.jpg" };
        var photo2 = new Photo { AlbumId = album.Id, UploaderId = "user1", FileName = "2.jpg", StoragePath = "2.jpg" };
        db.Photos.AddRange(photo1, photo2);
        await db.SaveChangesAsync();

        var r1 = await service.ToggleReactionAsync(photo1.Id, "user2", ReactionType.Like);
        var r2 = await service.ToggleReactionAsync(photo2.Id, "user2", ReactionType.Dislike);

        Assert.Equal(1, r1.Likes);
        Assert.Equal("Like", r1.UserReaction);
        Assert.Equal(1, r2.Dislikes);
        Assert.Equal("Dislike", r2.UserReaction);
    }
}
