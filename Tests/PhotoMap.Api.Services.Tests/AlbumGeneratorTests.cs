using PhotoMap.Api.Services.Services;

namespace PhotoMap.Api.Services.Tests;

public class AlbumGeneratorTests
{
    // Minsk (1) is where the user lives, Rome (2) and Venice (3) are away, all in their countries
    private static AlbumTimelineItem Photo(long id, DateTimeOffset taken, long? cityId, string? cityName = null,
        string? countryName = null, bool hasGps = true, bool isPng = false) =>
        new(false, id, taken, hasGps, cityId, cityName, countryName, isPng);

    private static AlbumTimelineItem Video(long id, DateTimeOffset taken, long? cityId, string? cityName = null,
        string? countryName = null, bool hasGps = true) =>
        new(true, id, taken, hasGps, cityId, cityName, countryName, false);

    private static DateTimeOffset On(int year, int month, int day) => new(year, month, day, 12, 0, 0, TimeSpan.Zero);

    // five photos at home, so that Minsk is where the user lives
    private static AlbumTimelineItem[] Home() =>
    [
        Photo(1, On(2025, 1, 1), 1, "Minsk", "Belarus"),
        Photo(2, On(2025, 2, 1), 1, "Minsk", "Belarus"),
        Photo(3, On(2025, 3, 1), 1, "Minsk", "Belarus"),
        Photo(4, On(2025, 4, 1), 1, "Minsk", "Belarus"),
        Photo(5, On(2025, 5, 1), 1, "Minsk", "Belarus"),
    ];

    [Fact]
    public void Generate_ShouldMakeAnAlbumOfTheTripAwayFromHome_NamedAfterItsPlaceAndDates()
    {
        // Arrange
        var timeline = Home().Concat(new[]
        {
            Photo(6, On(2025, 12, 25), 2, "Rome", "Italy"),
            Video(7, On(2025, 12, 26), 2, "Rome", "Italy"),
            Photo(8, On(2025, 12, 27), 2, "Rome", "Italy"),
            Photo(9, On(2025, 12, 28), 1, "Minsk", "Belarus"),
        }).ToArray();

        // Act
        var albums = AlbumGenerator.Generate(timeline);

        // Assert
        var album = Assert.Single(albums);
        Assert.Equal("Rome, Italy (25 - 27 December 2025)", album.Name);
        Assert.Equal([6L, 8L], album.Items.Where(a => !a.IsVideo).Select(a => a.Id).ToArray());
        Assert.Equal([7L], album.Items.Where(a => a.IsVideo).Select(a => a.Id).ToArray());
    }

    [Fact]
    public void Generate_ShouldNameACountryOnlyTripAfterItsCountry()
    {
        // Arrange: away, but not geocoded to a city
        var timeline = Home().Concat(new[]
        {
            Photo(6, On(2025, 12, 25), null, null, "Italy"),
            Photo(7, On(2025, 12, 26), null, null, "Italy"),
            Photo(8, On(2025, 12, 27), null, null, "Italy"),
        }).ToArray();

        // Act
        var albums = AlbumGenerator.Generate(timeline);

        // Assert
        var album = Assert.Single(albums);
        Assert.Equal("Italy (25 - 27 December 2025)", album.Name);
    }

    [Fact]
    public void Generate_ShouldIncludeTheItemsWithoutGpsBetweenTheFirstAndTheLastOfTheTrip_ButNotPngImages()
    {
        // Arrange
        var timeline = Home().Concat(new[]
        {
            Photo(6, On(2025, 12, 25), 2, "Rome", "Italy"),
            Photo(7, On(2025, 12, 26), null, null, null, hasGps: false),
            Photo(8, On(2025, 12, 26), 2, "Rome", "Italy", isPng: true),
            Photo(9, On(2025, 12, 27), 2, "Rome", "Italy"),
            // after the last one away: not in the trip
            Photo(10, On(2025, 12, 28), null, null, null, hasGps: false),
            Photo(11, On(2025, 12, 29), 1, "Minsk", "Belarus"),
        }).ToArray();

        // Act
        var albums = AlbumGenerator.Generate(timeline);

        // Assert
        var album = Assert.Single(albums);
        Assert.Equal([6L, 7L, 9L], album.Items.Select(a => a.Id).ToArray());
    }

    [Fact]
    public void Generate_ShouldEndTheTripWhenTheUserComesHome_AndNotMakeAnAlbumOfFewerThanThreeItems()
    {
        // Arrange: two separate visits to Rome, of two items and of one
        var timeline = Home().Concat(new[]
        {
            Photo(6, On(2025, 6, 1), 2, "Rome", "Italy"),
            Photo(7, On(2025, 6, 2), 2, "Rome", "Italy"),
            Photo(8, On(2025, 6, 3), 1, "Minsk", "Belarus"),
            Photo(9, On(2025, 7, 1), 2, "Rome", "Italy"),
            Photo(10, On(2025, 7, 2), 1, "Minsk", "Belarus"),
        }).ToArray();

        // Act
        var albums = AlbumGenerator.Generate(timeline);

        // Assert
        Assert.Empty(albums);
    }

    [Fact]
    public void Generate_ShouldSplitTheTripWhenTheItemsAwayAreMoreThanAWeekApart()
    {
        // Arrange
        var timeline = Home().Concat(new[]
        {
            Photo(6, On(2025, 6, 1), 2, "Rome", "Italy"),
            Photo(7, On(2025, 6, 2), 2, "Rome", "Italy"),
            Photo(8, On(2025, 6, 3), 2, "Rome", "Italy"),
            Photo(9, On(2025, 6, 20), 3, "Venice", "Italy"),
            Photo(10, On(2025, 6, 21), 3, "Venice", "Italy"),
            Photo(11, On(2025, 6, 22), 3, "Venice", "Italy"),
        }).ToArray();

        // Act
        var albums = AlbumGenerator.Generate(timeline);

        // Assert
        Assert.Equal(2, albums.Count);
        Assert.Equal("Rome, Italy (1 - 3 June 2025)", albums[0].Name);
        Assert.Equal("Venice, Italy (20 - 22 June 2025)", albums[1].Name);
    }

    [Fact]
    public void Generate_ShouldKeepOneTripOfSeveralPlacesTogether_NamedAfterAllOfThem()
    {
        // Arrange
        var timeline = Home().Concat(new[]
        {
            Photo(6, On(2025, 6, 1), 2, "Rome", "Italy"),
            Photo(7, On(2025, 6, 2), 2, "Rome", "Italy"),
            Photo(8, On(2025, 6, 3), 3, "Venice", "Italy"),
            Photo(9, On(2025, 6, 4), 2, "Rome", "Italy"),
        }).ToArray();

        // Act
        var albums = AlbumGenerator.Generate(timeline);

        // Assert
        var album = Assert.Single(albums);
        Assert.Equal("Rome, Venice, Italy (1 - 4 June 2025)", album.Name);
        Assert.Equal(4, album.Items.Count);
    }

    [Fact]
    public void Generate_ShouldNameOnlyTheCountries_WhenTheTripSpansCountries()
    {
        // Arrange: Rome and Venice in Italy, then Paris in France, all within a week of each other
        var timeline = Home().Concat(new[]
        {
            Photo(6, On(2025, 6, 1), 2, "Rome", "Italy"),
            Photo(7, On(2025, 6, 2), 3, "Venice", "Italy"),
            Photo(8, On(2025, 6, 3), 4, "Paris", "France"),
            // a country with no city in it
            Photo(9, On(2025, 6, 4), null, null, "Spain"),
        }).ToArray();

        // Act
        var albums = AlbumGenerator.Generate(timeline);

        // Assert
        var album = Assert.Single(albums);
        Assert.Equal("Italy, France, Spain (1 - 4 June 2025)", album.Name);
    }

    [Fact]
    public void Generate_ShouldNameEveryCountry_WhenNoItemIsGeocodedToACity()
    {
        // Arrange
        var timeline = Home().Concat(new[]
        {
            Photo(6, On(2025, 6, 1), null, null, "Italy"),
            Photo(7, On(2025, 6, 2), null, null, "France"),
            Photo(8, On(2025, 6, 3), null, null, "Italy"),
        }).ToArray();

        // Act
        var albums = AlbumGenerator.Generate(timeline);

        // Assert
        var album = Assert.Single(albums);
        Assert.Equal("Italy, France (1 - 3 June 2025)", album.Name);
    }

    [Fact]
    public void Generate_ShouldMakeNoAlbums_WhenNoItemIsGeocodedToACity()
    {
        // Arrange
        var timeline = new[]
        {
            Photo(1, On(2025, 1, 1), null, null, "Italy"),
            Photo(2, On(2025, 1, 2), null, null, "Italy"),
            Photo(3, On(2025, 1, 3), null, null, "Italy"),
        };

        // Act
        var albums = AlbumGenerator.Generate(timeline);

        // Assert
        Assert.Empty(albums);
    }
}
