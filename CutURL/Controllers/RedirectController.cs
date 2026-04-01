using CutURL.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CutURL.Controllers
{
    public class RedirectController : Controller
    {
        private readonly IUrlService _urlService;

        public RedirectController(IUrlService urlService)
        {
            _urlService = urlService;
        }

        [HttpGet("/{shortUrl}")]
        public async Task<IActionResult> RedirectToLongUrl(string shortUrl)
        {
            var url = await _urlService.GetByShortUrlAsync(shortUrl);

            if (url == null)
                return NotFound();

            await _urlService.RegisterClickAsync(shortUrl);


            return Redirect(url.LongUrl);
        }
    }
}