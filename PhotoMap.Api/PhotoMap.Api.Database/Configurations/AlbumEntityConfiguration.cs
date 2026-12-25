using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PhotoMap.Api.Database.Entities;

namespace PhotoMap.Api.Database.Configurations
{
    public class AlbumEntityConfiguration : IEntityTypeConfiguration<AlbumEntity>
    {
        public void Configure(EntityTypeBuilder<AlbumEntity> builder)
        {
            builder.HasKey(a => a.Id);
            builder.Property(a => a.Name).IsRequired();
            builder.ToTable("albums");

            // the albums of a user, latest first
            builder.HasIndex(a => new { a.UserId, a.StartsOn });

            builder.HasOne(a => a.User).WithMany().HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
