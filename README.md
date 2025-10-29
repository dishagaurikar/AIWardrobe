# AI Wardrobe — Smart Outfit Suggester (ASP.NET Core MVC)

**Project:** AI Wardrobe — suggest outfits from a digital wardrobe (no DB required).  
**Author:** Disha Gaurikar (replace if needed)  
**Repo:** https://github.com/dishagaurikar/AIWardrobeMVC.git

---

## 🎯 Overview
AI Wardrobe is an ASP.NET Core MVC app that stores wardrobe items (images + metadata) and suggests outfit combinations based on season, occasion and preferred color. All data is stored locally (sample JSON or wwwroot uploads) — **no database required**.

---

## 🔧 Features
- Upload clothing items (image + tags)
- Auto-detect color/season from tags
- Suggest outfits (Top + Bottom + Shoes) based on:
  - Season
  - Occasion (party, meeting, etc.)
  - Preferred color
  - Desired formality
- Exportable UI-ready suggestions
- Simple, beautiful Bootstrap 5 UI

---

## Requirements
- .NET 6 SDK or later installed (https://dotnet.microsoft.com/)
- Visual Studio 2022 / VS Code (recommended)
- Git

---

## ⚙️ How to run (local)
1. Clone repo:
```bash
git clone https://github.com/dishagaurikar/AIWardrobeMVC.git
cd AIWardrobeMVC

How to Run

Choose an occasion and preferred color.

Click on Suggest Outfit.

The app will show outfit combinations with images and formality scores.

🧩 Tech Stack

ASP.NET Core MVC (.NET 8)

HTML, CSS, Bootstrap

C#

No Database (In-memory data)

📸 Features

Outfit suggestions by AI logic

Season & color-based recommendations

Clean and beautiful user interface

No database setup needed