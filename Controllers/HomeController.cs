using CWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Text.Json;

namespace CWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly PersonContext _personContext;
        public HomeController(PersonContext personContext)
        {
            _personContext = personContext;
        }


        public IActionResult Index()
        {

            // Pfad zur JSON-Datei
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "collection.json");

            // JSON-Datei lesen
            var jsonData = System.IO.File.ReadAllText(filePath);

            // Deserialisieren
            var places = JsonSerializer.Deserialize<List<Place>>(jsonData);

            // Optional: Falls Place.Date als DateTime ist, konvertieren
            // places = places.Select(p => new Place { Description = p.Description, ImageURL = p.ImageURL, Date = DateTime.Parse(p.Date) }).ToList();

            return View(places);
        }


        public IActionResult Person()
        {
            // Use your DbContext
            var persons = _personContext.People
                .Include(p => p.Adress)
                .ThenInclude(a => a.Fed)
                .ToList();

            return View(persons);
        }

        public IActionResult NewPerson()
        {
            // Hole alle Bundesländer aus der DB
            ViewBag.Fedstates = _personContext.Fedstates
                                        .Select(f => new { f.FedId, f.FedName })
                                        .ToList();

            return View();
        }




        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

    }
}
