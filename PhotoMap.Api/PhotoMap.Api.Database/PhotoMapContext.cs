using System.Collections.Concurrent;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;
using PhotoMap.Api.Database.Configurations;
using PhotoMap.Api.Database.Entities;

namespace PhotoMap.Api.Database
{
    public class PhotoMapContext : DbContext
    {
        private static readonly ConcurrentDictionary<string, NpgsqlDataSource> DataSources = new();

        private readonly IConfiguration? _configuration;

        public DbSet<UserEntity> Users { get; set; } = null!;
        public DbSet<PhotoEntity> Photos { get; set; } = null!;
        public DbSet<PhotoSourceEntity> PhotoSources { get; set; } = null!;
        public DbSet<UserPhotoSourceStatusEntity> UserPhotoSourcesStatuses { get; set; } = null!;
        public DbSet<UserPhotoSourceEntity> UserPhotoSources { get; set; } = null!;
        public DbSet<FailedFileEntity> FailedFiles { get; set; } = null!;
        public DbSet<FailedDownloadEntity> FailedDownloads { get; set; } = null!;
        public DbSet<PhotoCategoryEntity> PhotoCategories { get; set; } = null!;
        public DbSet<TagEntity> Tags { get; set; } = null!;
        public DbSet<PhotoTagEntity> PhotoTags { get; set; } = null!;
        public DbSet<VideoEntity> Videos { get; set; } = null!;
        public DbSet<UserVideoSourceStatusEntity> UserVideoSourcesStatuses { get; set; } = null!;
        public DbSet<UserOtherUploadsStatusEntity> UserOtherUploadsStatuses { get; set; } = null!;
        public DbSet<OutboxMessageEntity> OutboxMessages { get; set; } = null!;
        public DbSet<CompletedMaintenanceTaskEntity> CompletedMaintenanceTasks { get; set; } = null!;
        public DbSet<LocationEntity> Locations { get; set; } = null!;
        public DbSet<PhotoLocationEntity> PhotoLocations { get; set; } = null!;
        public DbSet<VideoLocationEntity> VideoLocations { get; set; } = null!;
        public DbSet<VideoTagEntity> VideoTags { get; set; } = null!;
        public DbSet<AlbumEntity> Albums { get; set; } = null!;
        public DbSet<AlbumPhotoEntity> AlbumPhotos { get; set; } = null!;
        public DbSet<AlbumVideoEntity> AlbumVideos { get; set; } = null!;
        public DbSet<AlbumGroupEntity> AlbumGroups { get; set; } = null!;
        public DbSet<AlbumGroupAlbumEntity> AlbumGroupAlbums { get; set; } = null!;

        public PhotoMapContext(IConfiguration? configuration, DbContextOptions<PhotoMapContext> options)
            : base(options)
        {
            _configuration = configuration;
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new UserEntityConfiguration());
            modelBuilder.ApplyConfiguration(new PhotoEntityConfiguration());
            modelBuilder.ApplyConfiguration(new PhotoSourceEntityConfiguration());
            modelBuilder.ApplyConfiguration(new UserPhotoSourceEntityConfiguration());
            modelBuilder.ApplyConfiguration(new UserPhotoSourceStatusEntityConfiguration());
            modelBuilder.ApplyConfiguration(new FailedFileEntityConfiguration());
            modelBuilder.ApplyConfiguration(new FailedDownloadEntityConfiguration());
            modelBuilder.ApplyConfiguration(new PhotoCategoryEntityConfiguration());
            modelBuilder.ApplyConfiguration(new TagEntityConfiguration());
            modelBuilder.ApplyConfiguration(new PhotoTagEntityConfiguration());
            modelBuilder.ApplyConfiguration(new VideoEntityConfiguration());
            modelBuilder.ApplyConfiguration(new UserVideoSourceStatusEntityConfiguration());
            modelBuilder.ApplyConfiguration(new UserOtherUploadsStatusEntityConfiguration());
            modelBuilder.ApplyConfiguration(new OutboxMessageEntityConfiguration());
            modelBuilder.ApplyConfiguration(new CompletedMaintenanceTaskEntityConfiguration());
            modelBuilder.ApplyConfiguration(new LocationEntityConfiguration());
            modelBuilder.ApplyConfiguration(new PhotoLocationEntityConfiguration());
            modelBuilder.ApplyConfiguration(new VideoLocationEntityConfiguration());
            modelBuilder.ApplyConfiguration(new VideoTagEntityConfiguration());
            modelBuilder.ApplyConfiguration(new AlbumEntityConfiguration());
            modelBuilder.ApplyConfiguration(new AlbumPhotoEntityConfiguration());
            modelBuilder.ApplyConfiguration(new AlbumVideoEntityConfiguration());
            modelBuilder.ApplyConfiguration(new AlbumGroupEntityConfiguration());
            modelBuilder.ApplyConfiguration(new AlbumGroupAlbumEntityConfiguration());
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (_configuration == null || optionsBuilder.IsConfigured)
            {
                return;
            }

            var connectionString = _configuration["ConnectionString"]
                                   ?? throw new InvalidOperationException("Configuration property ConnectionString not specified.");

            optionsBuilder
                .UseNpgsql(GetDataSource(connectionString))
                .UseSnakeCaseNamingConvention();
        }

        private static NpgsqlDataSource GetDataSource(string connectionString)
        {
            return DataSources.GetOrAdd(connectionString, a =>
            {
                var dataSourceBuilder = new NpgsqlDataSourceBuilder(a);

                // entities keep objects (e.g. ClientAuthSettings) in jsonb columns
                dataSourceBuilder.EnableDynamicJson();

                return dataSourceBuilder.Build();
            });
        }
    }
}
