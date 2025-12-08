# 🌍 CWeb – Simple Places Viewer (ASP.NET Core MVC)

A beginner-friendly ASP.NET Core MVC project that displays vacation destinations (“Urlaubsorte”) using a model, controller, view, and partial views.

This project is ideal for learning:

- MVC structure (Model–View–Controller)
- Passing data from a controller to a view
- Using partial views
- Basic HTML/CSS rendering
- Working with C# models

---

## 📌 Features

- Displays a list of places (image, description, date)
- Uses a strongly-typed model: `PlacesModel`
- Renders each place using a reusable partial view
- Clean and simple UI layout
- Beginner-friendly code structure

---

## 🏗️ Project Structure

CWeb/
│
├── Controllers/
│ └── HomeController.cs
│
├── Models/
│ └── PlacesModel.cs
│
├── Views/
│ ├── Home/
│ │ └── Index.cshtml
│ ├── Shared/
│ │ └── _PlaceCard.cshtml
│ └── _ViewImports.cshtml
│
└── wwwroot/
└── css, images, js...


---

## 📦 Model: `PlacesModel`

Located in `Models/PlacesModel.cs`:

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


This model holds the data for each place:

Description – short text describing the location

ImageURL – link to an image

Date – date of the trip or when added

🖼️ Partial View: _PlaceCard.cshtml

This partial is used to render each place as a card.

@model CWeb.Models.PlacesModel

<div class="card">
    <img src="@Model.ImageURL" alt="@Model.Description" style="width:300px;" />
    <div class="card-description">@Model.Description</div>
    <div class="card-date">@Model.Date.ToShortDateString()</div>
</div>

🏠 Main View: Index.cshtml

Loops through the list of places and renders each card:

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

🎮 Controller Example

Located in Controllers/HomeController.cs:

public IActionResult Index()
{
    var places = new List<PlacesModel>
    {
        new PlacesModel
        {
            Description = "Sunny beach in Spain",
            ImageURL = "/images/spain_beach.jpg",
            Date = new DateTime(2023, 6, 12)
        },
        new PlacesModel
        {
            Description = "Mountains in Austria",
            ImageURL = "/images/austria_mountains.jpg",
            Date = new DateTime(2024, 1, 3)
        }
    };

    return View(places);
}

🚀 How To Run

Clone the project

Open it in Visual Studio 2022

Press F5 or click Run

The browser will open and display the list of places

🎨 Optional Styling (CSS)

Add to wwwroot/css/site.css:

.card {
    background: #fff;
    padding: 15px;
    margin: 10px;
    width: 320px;
    border-radius: 10px;
    box-shadow: 0 4px 10px rgba(0,0,0,0.1);
}

.place-columns {
    display: flex;
    gap: 20px;
    flex-wrap: wrap;
    justify-content: center;
}

.card-description {
    font-size: 1.1rem;
    margin-top: 8px;
    font-weight: 600;
}

.card-date {
    color: #6d6d6d;
    font-size: 0.9rem;
}

📚 What You Learn From This Project

How to create and use C# models

Strongly-typed Razor views

Partial views (<partial>)

Basic MVC project structure

Rendering dynamic content

