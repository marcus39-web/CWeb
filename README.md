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
│   │   └── Person.cshtml
│   │   └── NewPerson.cshtml
│   │   └── EditPerson.cshtml
│   │   └── Privacy.cshtml
│   ├── Shared/
│   │   └── _Layout.cshtml
│   │   └── _PlaceCard.cshtml
│   │   └── _PersonCard.cshtml
│   │   └── _NewPersonCard.cshtml
│   │   └── _EditPersonCard_.cshtml
│   └── _ViewImports.cshtml
└── wwwroot/
    ├── css/
    ├── images/
    └── js/
```


---

## 📦 Model (`Place.cs`)

```csharp
namespace CWeb.Models
{
    public class Place
    {
        public string? Description { get; set; }
        public string? ImageURL { get; set; }
        public string? Date { get; set; }
    }
}

```

## Scaffolding

```
dotnet ef dbcontext scaffold "Server=10.50.118.35,1433;Database=person;User Id=rain;Password=MyStrongPassword123;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer -o Models
````