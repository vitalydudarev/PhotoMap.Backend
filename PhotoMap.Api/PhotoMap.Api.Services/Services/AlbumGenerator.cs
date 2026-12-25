using System.Globalization;

namespace PhotoMap.Api.Services.Services;

/// <summary>
/// One photo or video of a user's camera uploads on the timeline the albums are generated from, by when it was
/// taken and where, as its reverse geocoding tells.
/// </summary>
/// <param name="IsVideo">Whether the item is a video rather than a photo.</param>
/// <param name="Id">The ID of the photo or the video.</param>
/// <param name="Taken">When it was taken.</param>
/// <param name="HasGps">Whether it has a GPS location.</param>
/// <param name="CityId">The ID of the city it was taken in; null without GPS, or not geocoded to a city.</param>
/// <param name="CityName">The name of that city; null with the ID.</param>
/// <param name="CountryName">The name of the country it was taken in; null without GPS, or not geocoded to one.</param>
/// <param name="IsPng">Whether it is a PNG image, which is never in an album.</param>
public record AlbumTimelineItem(bool IsVideo, long Id, DateTimeOffset Taken, bool HasGps, long? CityId,
    string? CityName, string? CountryName, bool IsPng);

/// <summary>
/// An album generated from a trip away from where the user lives: its name and the items in it, taken first first.
/// </summary>
public record GeneratedAlbum(string Name, DateTimeOffset StartsOn, DateTimeOffset EndsOn,
    IReadOnlyList<AlbumTimelineItem> Items);

/// <summary>
/// Generates the albums of a trip from the timeline of the camera uploads of a user, photos and videos together.
/// Where the user lives is the city most of the geocoded items were taken in. A trip is a run of items taken away
/// from there: it ends when an item is taken at home again, or when the items away are more than a week apart. An
/// item without GPS between the first and the last item of a trip is in the trip too; PNG images never are. A run
/// of fewer than three items is no album.
/// </summary>
public static class AlbumGenerator
{
    /// <summary>
    /// The fewest items an album holds.
    /// </summary>
    public const int MinItems = 3;

    /// <summary>
    /// How far apart in time the items of one trip at most may be taken: further apart, and the trip is over even
    /// when nobody came home in between.
    /// </summary>
    public static readonly TimeSpan MaxGap = TimeSpan.FromDays(7);

    /// <summary>
    /// The albums of the timeline, oldest trip first.
    /// </summary>
    public static IReadOnlyList<GeneratedAlbum> Generate(IEnumerable<AlbumTimelineItem> timeline)
    {
        // a PNG image is in no album, and tells nothing about where or when the trip was
        var items = timeline.Where(a => !a.IsPng).OrderBy(a => a.Taken).ToList();

        var homeCityId = HomeCityId(items);
        if (homeCityId == null)
        {
            return [];
        }

        var albums = new List<GeneratedAlbum>();
        var trip = new List<AlbumTimelineItem>();

        // the items without GPS since the last one away: they join the trip only when another one away follows
        // them, so the ones before the first and after the last one away are left out
        var withoutGps = new List<AlbumTimelineItem>();
        DateTimeOffset? lastAwayTaken = null;

        void Flush()
        {
            if (trip.Count >= MinItems)
            {
                albums.Add(ToAlbum(trip));
            }

            trip.Clear();
            withoutGps.Clear();
            lastAwayTaken = null;
        }

        foreach (var item in items)
        {
            if (!item.HasGps)
            {
                if (trip.Count > 0)
                {
                    withoutGps.Add(item);
                }

                continue;
            }

            if (item.CityId == homeCityId)
            {
                // taken at home: the trip is over, and the items without GPS after its last one are left out
                Flush();
                continue;
            }

            // taken away from home
            if (lastAwayTaken is { } lastAway && item.Taken - lastAway > MaxGap)
            {
                Flush();
            }

            trip.AddRange(withoutGps);
            withoutGps.Clear();
            trip.Add(item);
            lastAwayTaken = item.Taken;
        }

        Flush();

        return albums;
    }

    /// <summary>
    /// The city most geocoded items were taken in, by its ID; the one taken in first when two are tied. Null when
    /// no item is geocoded to a city, so where the user lives cannot be told.
    /// </summary>
    private static long? HomeCityId(IReadOnlyList<AlbumTimelineItem> items)
    {
        return items
            .Where(a => a.CityId is { } && a.HasGps)
            .GroupBy(a => a.CityId!.Value)
            .OrderByDescending(a => a.Count())
            .ThenBy(a => a.Min(b => b.Taken))
            .Select(a => (long?)a.Key)
            .FirstOrDefault();
    }

    private static GeneratedAlbum ToAlbum(IReadOnlyList<AlbumTimelineItem> trip)
    {
        var startsOn = trip[0].Taken;
        var endsOn = trip[^1].Taken;

        return new GeneratedAlbum($"{PlaceName(trip)} ({DateRange(startsOn, endsOn)})", startsOn, endsOn, trip.ToList());
    }

    /// <summary>
    /// The places the trip was taken in, in the order they were taken in. When the trip spans several countries, only
    /// the countries are named, such as "Italy, France"; in one country, every city in it is named with the country,
    /// such as "Rome, Venice, Italy". "Trip" when nothing is geocoded.
    /// </summary>
    private static string PlaceName(IReadOnlyList<AlbumTimelineItem> trip)
    {
        var countries = DistinctNames(trip.Select(a => a.CountryName));

        // several countries: the cities would only repeat them, so only the countries are named
        if (countries.Count > 1)
        {
            return string.Join(", ", countries);
        }

        var cities = new List<string>();
        var seenCities = new HashSet<long>();

        foreach (var item in trip)
        {
            if (item.CityId is { } cityId && item.CityName != null && seenCities.Add(cityId))
            {
                cities.Add(item.CityName);
            }
        }

        if (countries.Count == 1)
        {
            var country = countries[0];

            if (cities.Count == 0)
            {
                return country;
            }

            return cities.Count == 1 &&
                   string.Equals(cities[0], country, StringComparison.CurrentCultureIgnoreCase)
                ? cities[0]
                : $"{string.Join(", ", cities)}, {country}";
        }

        return cities.Count > 0 ? string.Join(", ", cities) : "Trip";
    }

    /// <summary>
    /// The names given, without the empty ones and the ones given before, whatever their case, in the order given.
    /// </summary>
    private static IReadOnlyList<string> DistinctNames(IEnumerable<string?> names)
    {
        var distinct = new List<string>();
        var seen = new HashSet<string>(StringComparer.CurrentCultureIgnoreCase);

        foreach (var name in names)
        {
            if (name != null && seen.Add(name))
            {
                distinct.Add(name);
            }
        }

        return distinct;
    }

    /// <summary>
    /// The dates of the trip as "25 December 2025", "25 - 27 December 2025", and so on from one month or year to
    /// the next.
    /// </summary>
    private static string DateRange(DateTimeOffset startsOn, DateTimeOffset endsOn)
    {
        var start = startsOn.Date;
        var end = endsOn.Date;

        if (start == end)
        {
            return start.ToString("d MMMM yyyy", CultureInfo.InvariantCulture);
        }

        if (start.Year == end.Year && start.Month == end.Month)
        {
            return $"{start.Day} - {end.ToString("d MMMM yyyy", CultureInfo.InvariantCulture)}";
        }

        if (start.Year == end.Year)
        {
            return $"{start.ToString("d MMMM", CultureInfo.InvariantCulture)} - " +
                   end.ToString("d MMMM yyyy", CultureInfo.InvariantCulture);
        }

        return $"{start.ToString("d MMMM yyyy", CultureInfo.InvariantCulture)} - " +
               end.ToString("d MMMM yyyy", CultureInfo.InvariantCulture);
    }
}
