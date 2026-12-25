using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PhotoMap.Api.Database.Entities;

namespace PhotoMap.Api.Database.Configurations
{
    public class AlbumVideoEntityConfiguration : IEntityTypeConfiguration<AlbumVideoEntity>
    {
        public void Configure(EntityTypeBuilder<AlbumVideoEntity> builder)
        {
            builder.HasKey(a => new { a.AlbumId, a.VideoId });
            builder.ToTable("album_videos");

            // deleting an album takes its videos off it, and deleting a video takes it off every album
            builder.HasOne(a => a.Album).WithMany(a => a.Videos).HasForeignKey(a => a.AlbumId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(a => a.Video).WithMany().HasForeignKey(a => a.VideoId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
