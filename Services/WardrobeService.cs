using AIWardrobeMVC.Models;
using System.Collections.Generic;
using System.Linq;

namespace AIWardrobeMVC.Services
{
    public class WardrobeService : IWardrobeService
    {
        private readonly List<ClothingItem> _items;

        public WardrobeService()
        {
            _items = new List<ClothingItem>
            {
                new ClothingItem { Id="1", Name="Red Party Dress", Type="Top", Color="Red", Season="summer", Formality=7, ImagePath="/images/red-dress.jpg" },
                new ClothingItem { Id="2", Name="Black Blazer", Type="Top", Color="Black", Season="winter", Formality=9, ImagePath="/images/black-blazzer.jpg" },
                new ClothingItem { Id="3", Name="Blue Jeans", Type="Bottom", Color="Blue", Season="summer", Formality=4, ImagePath="/images/jeans.jpg" },
                new ClothingItem { Id="4", Name="White Heels", Type="Shoes", Color="White", Season="summer", Formality=8, ImagePath="/images/white_heels.jpg" },
                new ClothingItem { Id="5", Name="Golden Gown", Type="Top", Color="Gold", Season="winter", Formality=10, ImagePath="/images/golden_gown.jpg" }
            };
        }

        public List<ClothingItem> GetAll() => _items;
        public ClothingItem GetById(string id) => _items.FirstOrDefault(i => i.Id == id);
        public void Add(ClothingItem item) => _items.Add(item);
        public void Remove(string id) => _items.RemoveAll(i => i.Id == id);
        public void SaveImage(Microsoft.AspNetCore.Http.IFormFile file, string savePath) { }

        public IEnumerable<Outfit> SuggestOutfits(List<string> contextTags, int desiredFormality, int maxResults = 6)
        {
            var scored = _items.Select(i => new
            {
                Item = i,
                Score = CalculateScore(i, contextTags, desiredFormality)
            })
            .OrderByDescending(x => x.Score)
            .Take(maxResults)
            .ToList();

            // Create simple top+bottom+shoe combinations
            var tops = scored.Where(x => x.Item.Type == "Top").Select(x => x.Item).ToList();
            var bottoms = scored.Where(x => x.Item.Type == "Bottom").Select(x => x.Item).ToList();
            var shoes = scored.Where(x => x.Item.Type == "Shoes").Select(x => x.Item).ToList();

            var outfits = new List<Outfit>();
            foreach (var top in tops)
            {
                foreach (var bottom in bottoms)
                {
                    foreach (var shoe in shoes)
                    {
                        double score = (top.Formality + bottom.Formality + shoe.Formality) / 3.0;
                        outfits.Add(new Outfit { Top = top, Bottom = bottom, Shoes = shoe, Score = score });
                    }
                }
            }

            return outfits.OrderByDescending(o => o.Score).Take(maxResults);
        }

        private double CalculateScore(ClothingItem item, List<string> tags, int desiredFormality)
        {
            double tagScore = tags.Any(tag =>
                item.Color.ToLower().Contains(tag) ||
                item.Season.ToLower().Contains(tag) ||
                item.Name.ToLower().Contains(tag)) ? 5 : 0;

            double formalityScore = 10 - System.Math.Abs(item.Formality - desiredFormality);
            return tagScore + formalityScore;
        }
    }
}
