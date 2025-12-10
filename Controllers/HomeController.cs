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
                .OrderBy(p => p.LastName)
                .ThenBy(p => p.FirstName)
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddPerson(Person person)
        {
            if (ModelState.IsValid)
            {
                // Adresse der Person zuweisen, falls noch null
                if (person.Adress != null)
                {
                    _personContext.Adresses.Add(person.Adress);
                }

                // Person speichern
                _personContext.People.Add(person);

                // Änderungen in DB speichern
                _personContext.SaveChanges();

                // Set success message
                TempData["success"] = $"Die Person {person.FirstName} {person.LastName} wurde angelegt.";

                // Nach dem Hinzufügen zurück zur Personenliste
                return RedirectToAction("Person");
            }

            // Wenn ModelState ungültig ist, zurück zum Formular
            ViewBag.Fedstates = _personContext.Fedstates
                                            .Select(f => new { f.FedId, f.FedName })
                                            .ToList();
            return View("NewPerson", person);
        }

    }
}
