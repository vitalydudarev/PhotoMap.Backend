using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using PhotoMap.Api.DTOs;
using PhotoMap.Api.Services;

namespace PhotoMap.Api.Controllers
{
    [ApiController]
    [Route("api/mapbox")]
    public class MapboxController : ControllerBase
    {
        private readonly MapboxSettings _settings;

        public MapboxController(IOptions<MapboxSettings> settings)
        {
            _settings = settings.Value;
        }

        /// <summary>
        /// The access token the frontend draws the Mapbox Satellite map with, the same one the photos and videos are
        /// geocoded with. Not found when no token is configured.
        /// </summary>
        [HttpGet("token")]
        [ProducesResponseType(typeof(MapboxTokenDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetToken()
        {
            if (string.IsNullOrWhiteSpace(_settings.AccessToken))
            {
                return NotFound();
            }

            return Ok(new MapboxTokenDto { AccessToken = _settings.AccessToken });
        }
    }
}
