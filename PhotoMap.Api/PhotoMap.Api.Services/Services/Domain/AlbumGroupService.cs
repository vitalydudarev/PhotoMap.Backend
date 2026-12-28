using Microsoft.EntityFrameworkCore;
using PhotoMap.Api.Database;
using PhotoMap.Api.Database.Entities;
using PhotoMap.Api.Domain.Models;
using PhotoMap.Api.Domain.Services;

namespace PhotoMap.Api.Services.Services.Domain
{
    public class AlbumGroupService : IAlbumGroupService
    {
        private readonly PhotoMapContext _context;

        public AlbumGroupService(PhotoMapContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<AlbumGroup>> GetByUserIdAsync(long userId)
        {
            return await _context.AlbumGroups
                .AsNoTracking()
                .Where(a => a.UserId == userId)
                .OrderBy(a => a.CreatedOn)
                .ThenBy(a => a.Id)
                .Select(a => new AlbumGroup
                {
                    Id = a.Id,
                    UserId = a.UserId,
                    Name = a.Name,
                    AlbumIds = a.Albums.Select(b => b.AlbumId).ToList(),
                })
                .ToListAsync();
        }

        public async Task<AlbumGroup> CreateAsync(long userId, string name)
        {
            var entity = new AlbumGroupEntity
            {
                UserId = userId,
                Name = name.Trim(),
                CreatedOn = DateTimeOffset.UtcNow,
            };

            _context.AlbumGroups.Add(entity);
            await _context.SaveChangesAsync();

            return ToGroup(entity, []);
        }

        public async Task<AlbumGroup?> RenameAsync(long userId, long groupId, string name)
        {
            var entity = await _context.AlbumGroups
                .Include(a => a.Albums)
                .FirstOrDefaultAsync(a => a.UserId == userId && a.Id == groupId);

            if (entity == null)
            {
                return null;
            }

            entity.Name = name.Trim();
            await _context.SaveChangesAsync();

            return ToGroup(entity, entity.Albums.Select(a => a.AlbumId));
        }

        public async Task<bool> DeleteAsync(long userId, long groupId)
        {
            var entity = await _context.AlbumGroups
                .FirstOrDefaultAsync(a => a.UserId == userId && a.Id == groupId);

            if (entity == null)
            {
                return false;
            }

            _context.AlbumGroups.Remove(entity);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<AlbumGroup?> SetAlbumsAsync(long userId, long groupId, IReadOnlyList<long> albumIds)
        {
            var entity = await _context.AlbumGroups
                .Include(a => a.Albums)
                .FirstOrDefaultAsync(a => a.UserId == userId && a.Id == groupId);

            if (entity == null)
            {
                return null;
            }

            // only the albums of the user can go into their groups, each once
            var wanted = albumIds.Distinct().ToHashSet<long>();
            var existing = await _context.Albums
                .AsNoTracking()
                .Where(a => a.UserId == userId && wanted.Contains(a.Id))
                .Select(a => a.Id)
                .ToListAsync();
            var existingSet = existing.ToHashSet();

            var removed = entity.Albums.Where(a => !existingSet.Contains(a.AlbumId)).ToList();
            _context.AlbumGroupAlbums.RemoveRange(removed);

            var kept = entity.Albums.Where(a => existingSet.Contains(a.AlbumId)).Select(a => a.AlbumId).ToHashSet();

            foreach (var albumId in existingSet)
            {
                if (!kept.Contains(albumId))
                {
                    entity.Albums.Add(new AlbumGroupAlbumEntity {AlbumId = albumId});
                }
            }

            await _context.SaveChangesAsync();

            return ToGroup(entity, existingSet);
        }

        private static AlbumGroup ToGroup(AlbumGroupEntity entity, IEnumerable<long> albumIds)
        {
            return new AlbumGroup
            {
                Id = entity.Id,
                UserId = entity.UserId,
                Name = entity.Name,
                AlbumIds = albumIds.ToList(),
            };
        }
    }
}
