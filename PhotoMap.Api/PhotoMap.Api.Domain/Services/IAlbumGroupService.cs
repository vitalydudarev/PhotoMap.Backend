using PhotoMap.Api.Domain.Models;

namespace PhotoMap.Api.Domain.Services;

public interface IAlbumGroupService
{
    /// <summary>
    /// The album groups of the user, in the order they were made, with the IDs of the albums in each.
    /// </summary>
    Task<IReadOnlyList<AlbumGroup>> GetByUserIdAsync(long userId);

    /// <summary>
    /// Makes an album group with the name, holding no albums yet.
    /// </summary>
    /// <returns>The group made.</returns>
    Task<AlbumGroup> CreateAsync(long userId, string name);

    /// <summary>
    /// Renames the album group of the user.
    /// </summary>
    /// <returns>The group renamed; null when the user has no such group.</returns>
    Task<AlbumGroup?> RenameAsync(long userId, long groupId, string name);

    /// <summary>
    /// Deletes the album group of the user; the albums in it stay, they just belong to no group any more.
    /// </summary>
    /// <returns>Whether the group was deleted; false when the user has no such group.</returns>
    Task<bool> DeleteAsync(long userId, long groupId);

    /// <summary>
    /// Sets the albums of the album group of the user: the ones given are in it, the others are not. Albums that
    /// are not of the user are left out.
    /// </summary>
    /// <returns>The group with its albums; null when the user has no such group.</returns>
    Task<AlbumGroup?> SetAlbumsAsync(long userId, long groupId, IReadOnlyList<long> albumIds);
}
