namespace PhotoMap.Api.DTOs
{
    public class AlbumGroupDto
    {
        public long Id { get; set; }

        /// <summary>
        /// Such as "Family trips".
        /// </summary>
        public string Name { get; set; } = null!;

        /// <summary>
        /// The IDs of the albums in the group.
        /// </summary>
        public long[] AlbumIds { get; set; } = [];
    }

    /// <summary>
    /// The name of an album group being made or renamed.
    /// </summary>
    public class AlbumGroupInputDto
    {
        public string Name { get; set; } = null!;
    }

    /// <summary>
    /// The albums an album group is to hold.
    /// </summary>
    public class AlbumGroupAlbumsInputDto
    {
        public long[] AlbumIds { get; set; } = [];
    }
}
