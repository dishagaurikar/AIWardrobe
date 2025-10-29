using AIWardrobeMVC.Models;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;

namespace AIWardrobeMVC.Services
{
    public interface IWardrobeService
    {
        List<ClothingItem> GetAll();
        ClothingItem GetById(string id);
        void Add(ClothingItem item);
        void Remove(string id);
        void SaveImage(IFormFile file, string savePath);
        IEnumerable<Outfit> SuggestOutfits(List<string> contextTags, int desiredFormality, int maxResults = 6);
    }
}
