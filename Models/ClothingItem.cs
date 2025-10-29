using System;
using System.Collections.Generic;

namespace AIWardrobeMVC.Models
{
    public class ClothingItem
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();

        // Basic Details
        public string Name { get; set; }
        public string Type { get; set; }   // Top, Bottom, Shoes, Accessory
        public string Category { get; set; }  // Optional (Men, Women, Unisex)
        public string Season { get; set; }  // Summer, Winter, All
        public string Color { get; set; }   // e.g. Red, Black, Blue

        // Additional Attributes
        public List<string> Tags { get; set; } = new List<string>();
        public string ImagePath { get; set; }  // e.g. /images/red_dress.jpg
        public int Formality { get; set; } = 3;  // 1 casual → 10 formal
    }
}
