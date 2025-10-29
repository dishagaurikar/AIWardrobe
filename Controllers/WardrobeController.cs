using AIWardrobeMVC.Models;
using AIWardrobeMVC.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Linq;

namespace AIWardrobeMVC.Controllers
{
    public class WardrobeController : Controller
    {
        private readonly IWardrobeService _wardrobe;
        private readonly IWebHostEnvironment _env;

        public WardrobeController(IWardrobeService wardrobe, IWebHostEnvironment env)
        {
            _wardrobe = wardrobe;
            _env = env;
        }

        public IActionResult Index()
        {
            var items = _wardrobe.GetAll();
            return View(items);
        }

        [HttpPost]
public IActionResult Add(IFormFile imageFile, string name, string type, string tags, int formality = 3)
{
    if (imageFile == null || imageFile.Length == 0)
    {
        TempData["Error"] = "Please choose an image file.";
        return RedirectToAction("Index");
    }

    var ext = Path.GetExtension(imageFile.FileName);
    var fileName = $"{Guid.NewGuid()}{ext}";
    var virtualPath = $"/uploads/{fileName}";

    // save image
    try
    {
        _wardrobe.SaveImage(imageFile, fileName);

        var item = new ClothingItem
        {
            Name = string.IsNullOrWhiteSpace(name) ? "Untitled" : name.Trim(),
            Type = string.IsNullOrWhiteSpace(type) ? "Top" : type.Trim(),
            Tags = (tags ?? "").Split(',', System.StringSplitOptions.RemoveEmptyEntries).Select(t => t.Trim().ToLower()).ToList(),
            ImagePath = virtualPath,
            Formality = Math.Clamp(formality, 1, 10),
            // Color = DetectColorFromTags(tags) // <- single string color
        };

        _wardrobe.Add(item);
        TempData["Success"] = "Item added to wardrobe!";
    }
    catch (Exception ex)
    {
        TempData["Error"] = "Error saving image: " + ex.Message;
    }

    return RedirectToAction("Index");
}

        [HttpPost]
        public IActionResult Remove(string id)
        {
            _wardrobe.Remove(id);
            TempData["Success"] = "Item removed.";
            return RedirectToAction("Index");
        }

        private System.Collections.Generic.List<string> DetectColorsFromTags(string tags)
        {
            var colors = new System.Collections.Generic.List<string>();
            if (string.IsNullOrWhiteSpace(tags)) return colors;
            var parts = tags.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => t.Trim().ToLower());
            var knownColors = new[] { "white", "black", "blue", "red", "green", "yellow", "brown", "pink", "grey", "gray", "beige" };
            foreach (var p in parts)
            {
                if (knownColors.Contains(p)) colors.Add(p);
            }
            return colors;
        }
    }
}
