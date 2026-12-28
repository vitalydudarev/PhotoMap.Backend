namespace PhotoMap.Api.Database.Entities;

/// <summary>
/// An album group of the user: a name of their own for a set of their albums, such as "Family trips", see
/// <c>AlbumGroupAlbumEntity</c> for which albums are in it.
/// </summary>
public class AlbumGroupEntity
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public UserEntity? User { get; set; }
    public required string Name { get; set; }
    public required DateTimeOffset CreatedOn { get; set; }

    public List<AlbumGroupAlbumEntity> Albums { get; set; } = [];
}
