namespace PhotoMap.Api.DTOs;

/// <summary>
/// The Mapbox access token the frontend draws the Mapbox Satellite map with.
/// </summary>
public class MapboxTokenDto
{
    public required string AccessToken { get; set; }
}
