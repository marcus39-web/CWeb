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

        // GET: Show edit form
        public IActionResult EditPerson(int id)
        {
            var person = _personContext.People
                .Include(p => p.Adress)
                .ThenInclude(a => a.Fed)
                .FirstOrDefault(p => p.PersonId == id);

            if (person == null)
            {
                return NotFound();
            }

            // Load Fedstates for dropdown
            ViewBag.Fedstates = _personContext.Fedstates
                                    .Select(f => new { f.FedId, f.FedName })
                                    .ToList();

            return View(person);
        }

        // POST: Save edits
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditPerson(Person person)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Update the person and related address
                    _personContext.People.Update(person);

                    if (person.Adress != null)
                    {
                        _personContext.Adresses.Update(person.Adress);
                    }

                    _personContext.SaveChanges();

                    TempData["success"] = $"Die Person {person.FirstName} {person.LastName} wurde aktualisiert.";

                    return RedirectToAction("Person");
                }
                catch (DbUpdateException ex)
                {
                    // Optional: handle errors
                    ModelState.AddModelError("", "Fehler beim Speichern der Änderungen: " + ex.Message);
                }
            }

            // Reload Fedstates if ModelState is invalid
            ViewBag.Fedstates = _personContext.Fedstates
                                    .Select(f => new { f.FedId, f.FedName })
                                    .ToList();

            return View(person);
        }

        // GET or POST: Delete person
        public IActionResult DeletePerson(int id)
        {
            // Find the person by ID including the address
            var person = _personContext.People
                                       .Include(p => p.Adress)
                                       .FirstOrDefault(p => p.PersonId == id);

            if (person == null)
            {
                return NotFound();
            }

            try
            {
                // Remove address first if it exists (FK constraints)
                if (person.Adress != null)
                {
                    _personContext.Adresses.Remove(person.Adress);
                }

                // Remove person
                _personContext.People.Remove(person);

                // Save changes
                _personContext.SaveChanges();

                TempData["success"] = $"Die Person {person.FirstName} {person.LastName} wurde gelöscht.";

                return RedirectToAction("Person");
            }
            catch (DbUpdateException ex)
            {
                TempData["error"] = "Fehler beim Löschen der Person: " + ex.Message;
                return RedirectToAction("Person");
            }
        }


    }
}
