namespace PhotoMap.Api.Database.Entities;

/// <summary>
/// A video in an album, at a position: the photos and videos of an album are ordered by the dates they were taken.
/// </summary>
public class AlbumVideoEntity
{
    public long AlbumId { get; set; }
    public AlbumEntity? Album { get; set; }
    public long VideoId { get; set; }
    public VideoEntity? Video { get; set; }
    public int Position { get; set; }
}
