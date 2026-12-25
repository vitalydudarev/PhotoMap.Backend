using PhotoMap.Api.Domain.Models;

namespace PhotoMap.Api.Domain.Services;

public interface IAlbumService
{
    /// <summary>
    /// The albums of the user, the latest trip first.
    /// </summary>
    Task<IReadOnlyList<Album>> GetByUserIdAsync(long userId);

    /// <summary>
    /// The album of the user with the photos and videos in it, by the dates they were taken; null when the user has
    /// no such album.
    /// </summary>
    Task<AlbumDetail?> GetByUserIdAsync(long userId, long albumId);

    /// <summary>
    /// Replaces the generated albums of the user with the ones of their trips away from where they live, taken from
    /// the photos and videos of their camera uploads, see <c>AlbumGenerator</c>. Albums made by the user are kept.
    /// </summary>
    /// <returns>The albums of the user afterwards, the latest trip first.</returns>
    Task<IReadOnlyList<Album>> GenerateAsync(long userId);

    /// <summary>
    /// Generates the albums of every user with photos or videos, as <see cref="GenerateAsync"/> does for one user.
    /// </summary>
    /// <returns>How many generated albums there are afterwards, of every user together.</returns>
    Task<int> GenerateAllAsync();
}
