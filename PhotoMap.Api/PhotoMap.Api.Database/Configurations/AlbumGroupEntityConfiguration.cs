using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PhotoMap.Api.Database.Entities;

namespace PhotoMap.Api.Database.Configurations
{
    public class AlbumGroupEntityConfiguration : IEntityTypeConfiguration<AlbumGroupEntity>
    {
        public void Configure(EntityTypeBuilder<AlbumGroupEntity> builder)
        {
            builder.HasKey(a => a.Id);
            builder.Property(a => a.Name).IsRequired();
            builder.ToTable("album_groups");

            // the album groups of a user, in the order they were made
            builder.HasIndex(a => new { a.UserId, a.CreatedOn });

            builder.HasOne(a => a.User).WithMany().HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
