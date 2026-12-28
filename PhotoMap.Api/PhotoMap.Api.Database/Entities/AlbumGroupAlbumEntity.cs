namespace PhotoMap.Api.Database.Entities;

/// <summary>
/// An album in an album group. An album may be in several groups, or in none.
/// </summary>
public class AlbumGroupAlbumEntity
{
    public long AlbumGroupId { get; set; }
    public AlbumGroupEntity? AlbumGroup { get; set; }
    public long AlbumId { get; set; }
    public AlbumEntity? Album { get; set; }
}
