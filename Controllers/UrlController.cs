using Microsoft.AspNetCore.Mvc;
using UrlShortenerApi.DTOs;
using UrlShortenerApi.Services;

namespace UrlShortenerApi.Controllers
{
    [ApiController]
    [Route("api/url")]
    public class UrlController : ControllerBase
    {
        private readonly IUrlShortenerService _service;

        public UrlController(IUrlShortenerService service)
        {
            _service = service;
        }

        [HttpPost("shorten")]
        public async Task<IActionResult> Shorten([FromBody] ShortenUrlRequest request)
        {
            var result = await _service.ShortenAsync(request.OriginalUrl);

            return Ok(new ShortenUrlResponse
            {
                OriginalUrl = result.OriginalUrl,
                ShortUrl = $"{Request.Scheme}://{Request.Host}/api/url/{result.ShortCode}"
            });
        }

        [HttpGet("{code}")]
        public async Task<IActionResult> RedirectToOriginal(string code)
        {
            var mapping = await _service.GetByCodeAsync(code);
            if (mapping == null)
                return NotFound();

            return Redirect(mapping.OriginalUrl);
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string keyword)
        {
            return Ok(await _service.SearchAsync(keyword));
        }
    }
}
