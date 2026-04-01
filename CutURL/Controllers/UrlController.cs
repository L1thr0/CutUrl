using CutURL.Interfaces;
using CutURL.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace CutURL.Controllers
{
    public class UrlController : Controller
    {
        private readonly IUrlService _urlService;

        public UrlController(IUrlService urlService)
        {
            _urlService = urlService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var urls = await _urlService.GetAllAsync();
            return View(urls);
        }

        [HttpPost]
        public async Task<IActionResult> Create([Required] [Url] string longUrl)
        {
            if (!ModelState.IsValid)
            {
                var urls = await _urlService.GetAllAsync();
                return View("Index", urls);
            }

            await _urlService.CreateShortUrlAsync(longUrl);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(long id)
        {
            await _urlService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(long id)
        {
            var url = await _urlService.GetByIdAsync(id);

            if (url == null)
                return NotFound();

            return View(url);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(long id, [Required] [Url] string longUrl)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            await _urlService.UpdateAsync(id, longUrl);

            return RedirectToAction(nameof(Index));
        }
    }
}