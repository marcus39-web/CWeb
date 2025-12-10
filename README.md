# 🌍 CWeb – Simple Places Viewer (ASP.NET Core MVC)

![GitHub repo size](https://img.shields.io/github/repo-size/nrain116/CWeb)
![GitHub language count](https://img.shields.io/github/languages/count/nrain116/CWeb)
![GitHub top language](https://img.shields.io/github/languages/top/nrain116/CWeb)
![License](https://img.shields.io/github/license/nrain116/CWeb)

A beginner-friendly ASP.NET Core MVC project that displays vacation destinations (“Urlaubsorte”) using models, controllers, views, and partial views.  

This project is ideal for learning MVC, Razor views, partials, and C# model binding.

---

## 🚀 Features

- Displays places with **image**, **description**, and **date**
- Uses strongly-typed **C# models**
- Reusable **partial views** for rendering cards
- Simple and responsive UI

---

## 🏗️ Project Structure

```
CWeb/
├── Controllers/
│   └── HomeController.cs
├── Models/
│   └── Adress.cs
│   └── FedState.cs
│   └── Place.cs
│   └── Person.cs
│   └── PersonContext.cs
├── Views/
│   ├── Home/
│   │   └── Index.cshtml
│   ├── Shared/
│   │   └── _PlaceCard.cshtml
│   └── _ViewImports.cshtml
└── wwwroot/
    ├── css/
    ├── images/
    └── js/
```


---

## 📦 Model (`PlacesModel.cs`)

```csharp
namespace CWeb.Models
{
    public class PlacesModel
    {
        public string Description { get; set; } = string.Empty;
        public string ImageURL { get; set; } = string.Empty;
        public DateTime Date { get; set; }
    }
}
```
🖼️ Partial View (_PlaceCard.cshtml)
```
@model CWeb.Models.PlacesModel

<div class="card">
    <img src="@Model.ImageURL" alt="@Model.Description" style="width:300px;" />
    <div class="card-description">@Model.Description</div>
    <div class="card-date">@Model.Date.ToShortDateString()</div>
</div>
```
🏠 Main View (Index.cshtml)
```
@model IEnumerable<CWeb.Models.PlacesModel>

<div class="text-center">
    <h1 class="display-4">Urlaubsorte</h1>
</div>

<div class="place-columns">
    @foreach (var item in Model)
    {
        <partial name="_PlaceCard" model="item" />
    }
</div>
```
🎮 Controller Example (HomeController.cs)
```
public IActionResult Index()
{
    var places = new List<PlacesModel>
    {
        new() { Description = "Sunny beach in Spain", ImageURL = "/images/spain_beach.jpg", Date = new DateTime(2023,6,12) },
        new() { Description = "Mountains in Austria", ImageURL = "/images/austria_mountains.jpg", Date = new DateTime(2024,1,3) }
    };

    return View(places);
}
```
