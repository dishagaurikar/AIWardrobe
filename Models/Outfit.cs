using System.Collections.Generic;

namespace AIWardrobeMVC.Models
{
    public class Outfit
    {
        public ClothingItem Top { get; set; }
        public ClothingItem Bottom { get; set; }
        public ClothingItem Shoes { get; set; }
        public List<ClothingItem> Accessories { get; set; } = new List<ClothingItem>();
        public double Score { get; set; }
    }
}
