namespace PhotoMap.Api.Domain.Models;

/// <summary>
/// An album group of the user: a name of their own for a set of their albums, such as "Family trips". An album
/// may be in several groups, or in none.
/// </summary>
public class AlbumGroup
{
    public long Id { get; set; }
    public long UserId { get; set; }

    /// <summary>
    /// Such as "Family trips".
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// The IDs of the albums in the group.
    /// </summary>
    public required IReadOnlyList<long> AlbumIds { get; set; }
}
