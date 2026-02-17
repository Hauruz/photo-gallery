using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PhotoGallery.Domain.Entities;
using PhotoGallery.Infrastructure.Identity;

namespace PhotoGallery.Infrastructure.Persistence;

public class AppDbContext : IdentityDbContext<AppUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Album> Albums => Set<Album>();
    public DbSet<Photo> Photos => Set<Photo>();
    public DbSet<PhotoReaction> PhotoReactions => Set<PhotoReaction>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Album>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.OwnerId);
            e.Property(x => x.Title).IsRequired().HasMaxLength(200);
        });

        builder.Entity<Photo>(e =>
        {
            e.HasKey(x => x.Id);

            e.HasIndex(x => x.AlbumId);
            e.HasIndex(x => x.UploaderId);

            e.Property(x => x.FileName).IsRequired().HasMaxLength(260);
            e.Property(x => x.StoragePath).IsRequired().HasMaxLength(500);

            e.HasOne(x => x.Album)
             .WithMany(a => a.Photos)
             .HasForeignKey(x => x.AlbumId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<PhotoReaction>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.PhotoId, x.UserId }).IsUnique();

            e.HasOne(x => x.Photo)
             .WithMany(p => p.Reactions)
             .HasForeignKey(x => x.PhotoId)
             .OnDelete(DeleteBehavior.Cascade);
        });
    }
}