using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PhotoMap.Api.Database.Entities;

namespace PhotoMap.Api.Database.Configurations
{
    public class AlbumGroupAlbumEntityConfiguration : IEntityTypeConfiguration<AlbumGroupAlbumEntity>
    {
        public void Configure(EntityTypeBuilder<AlbumGroupAlbumEntity> builder)
        {
            builder.HasKey(a => new { a.AlbumGroupId, a.AlbumId });
            builder.ToTable("album_group_albums");

            // deleting a group or an album takes the album out of the group
            builder.HasOne(a => a.AlbumGroup).WithMany(a => a.Albums).HasForeignKey(a => a.AlbumGroupId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(a => a.Album).WithMany(a => a.GroupAlbums).HasForeignKey(a => a.AlbumId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
