namespace PhotoMap.Api.Database.Entities;

/// <summary>
/// A photo in an album, at a position: the photos and videos of an album are ordered by the dates they were taken.
/// </summary>
public class AlbumPhotoEntity
{
    public long AlbumId { get; set; }
    public AlbumEntity? Album { get; set; }
    public long PhotoId { get; set; }
    public PhotoEntity? Photo { get; set; }
    public int Position { get; set; }
}
