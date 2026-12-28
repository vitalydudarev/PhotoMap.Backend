using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PhotoMap.Api.Domain.Models;
using PhotoMap.Api.Domain.Services;
using PhotoMap.Api.DTOs;

namespace PhotoMap.Api.Controllers
{
    [ApiController]
    [Route("api/users/{userId:long}/album-groups")]
    public class AlbumGroupsController : ControllerBase
    {
        private readonly IAlbumGroupService _albumGroupService;

        public AlbumGroupsController(IAlbumGroupService albumGroupService)
        {
            _albumGroupService = albumGroupService;
        }

        /// <summary>
        /// The album groups of the user, in the order they were made, with the albums in each.
        /// </summary>
        /// <param name="userId">The ID of the user.</param>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AlbumGroupDto[]))]
        public async Task<IActionResult> GetUserAlbumGroups([FromRoute] long userId)
        {
            var groups = await _albumGroupService.GetByUserIdAsync(userId);

            return Ok(groups.Select(ToDto).ToArray());
        }

        /// <summary>
        /// Makes an album group with the name, holding no albums yet.
        /// </summary>
        /// <param name="userId">The ID of the user.</param>
        /// <param name="input">The name of the group.</param>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AlbumGroupDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateAlbumGroup([FromRoute] long userId, [FromBody] AlbumGroupInputDto input)
        {
            if (string.IsNullOrWhiteSpace(input.Name))
            {
                return BadRequest("An album group needs a name.");
            }

            var group = await _albumGroupService.CreateAsync(userId, input.Name);

            return Ok(ToDto(group));
        }

        /// <summary>
        /// Renames the album group of the user.
        /// </summary>
        /// <param name="userId">The ID of the user.</param>
        /// <param name="groupId">The ID of the group.</param>
        /// <param name="input">The new name of the group.</param>
        [HttpPut("{groupId:long}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AlbumGroupDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> RenameAlbumGroup([FromRoute] long userId, [FromRoute] long groupId,
            [FromBody] AlbumGroupInputDto input)
        {
            if (string.IsNullOrWhiteSpace(input.Name))
            {
                return BadRequest("An album group needs a name.");
            }

            var group = await _albumGroupService.RenameAsync(userId, groupId, input.Name);

            return group == null ? NotFound() : Ok(ToDto(group));
        }

        /// <summary>
        /// Deletes the album group of the user; the albums in it stay, they just belong to no group any more.
        /// </summary>
        /// <param name="userId">The ID of the user.</param>
        /// <param name="groupId">The ID of the group.</param>
        [HttpDelete("{groupId:long}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteAlbumGroup([FromRoute] long userId, [FromRoute] long groupId)
        {
            var deleted = await _albumGroupService.DeleteAsync(userId, groupId);

            return deleted ? NoContent() : NotFound();
        }

        /// <summary>
        /// Sets the albums of the album group of the user: the ones given are in it, the others are not.
        /// </summary>
        /// <param name="userId">The ID of the user.</param>
        /// <param name="groupId">The ID of the group.</param>
        /// <param name="input">The IDs of the albums to hold.</param>
        [HttpPut("{groupId:long}/albums")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AlbumGroupDto))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> SetAlbumGroupAlbums([FromRoute] long userId, [FromRoute] long groupId,
            [FromBody] AlbumGroupAlbumsInputDto input)
        {
            var group = await _albumGroupService.SetAlbumsAsync(userId, groupId, input.AlbumIds);

            return group == null ? NotFound() : Ok(ToDto(group));
        }

        private AlbumGroupDto ToDto(AlbumGroup group)
        {
            return new AlbumGroupDto
            {
                Id = group.Id,
                Name = group.Name,
                AlbumIds = group.AlbumIds.ToArray(),
            };
        }
    }
}
