using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PhotoMap.Api.Database.Entities;

namespace PhotoMap.Api.Database.Configurations
{
    public class AlbumPhotoEntityConfiguration : IEntityTypeConfiguration<AlbumPhotoEntity>
    {
        public void Configure(EntityTypeBuilder<AlbumPhotoEntity> builder)
        {
            builder.HasKey(a => new { a.AlbumId, a.PhotoId });
            builder.ToTable("album_photos");

            // deleting an album takes its photos off it, and deleting a photo takes it off every album
            builder.HasOne(a => a.Album).WithMany(a => a.Photos).HasForeignKey(a => a.AlbumId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(a => a.Photo).WithMany().HasForeignKey(a => a.PhotoId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
