using Microsoft.AspNetCore.Mvc;
using AIWardrobeMVC.Services;
using System.Collections.Generic;
using System.Linq;

namespace AIWardrobeMVC.Controllers
{
    public class SuggestController : Controller
    {
        private readonly IWardrobeService _wardrobeService;

        public SuggestController(IWardrobeService wardrobeService)
        {
            _wardrobeService = wardrobeService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Results(string season, string occasion, string color, int formality = 5)
        {
            // Build context tags based on inputs
            var tags = new List<string>();
            if (!string.IsNullOrWhiteSpace(season)) tags.Add(season.ToLower());
            if (!string.IsNullOrWhiteSpace(occasion)) tags.Add(occasion.ToLower());
            if (!string.IsNullOrWhiteSpace(color)) tags.Add(color.ToLower());

            // Get outfit suggestions from the service
            var outfits = _wardrobeService.SuggestOutfits(tags, formality, 9).ToList();

            // Filter outfits by color preference
            if (!string.IsNullOrWhiteSpace(color))
            {
                outfits = outfits
                    .Where(o =>
                        (o.Top?.Color?.ToLower().Contains(color.ToLower()) ?? false) ||
                        (o.Bottom?.Color?.ToLower().Contains(color.ToLower()) ?? false) ||
                        (o.Shoes?.Color?.ToLower().Contains(color.ToLower()) ?? false))
                    .ToList();
            }

            ViewBag.Occasion = occasion;
            ViewBag.Color = color;

            return View(outfits);
        }
    }
}
