using CWeb.Models;
using CWeb.Models.ViewModels;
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
            var persons = _personContext.People
                .Include(p => p.Adress)
                .ThenInclude(a => a.Fed)
                .Include(p => p.Appointments)
                .OrderBy(p => p.LastName)
                .ThenBy(p => p.FirstName)
                .ToList();

            var vmList = persons.Select(p => new PersonCreateViewModel
            {
                Person = p,
                Adress = p.Adress,
                Appointment = p.Appointments.FirstOrDefault() ?? new Appointment()
            }).ToList();

            return View(vmList);
        }

        public IActionResult NewPerson()
        {
            var model = new PersonCreateViewModel
            {
                Fedstates = _personContext.Fedstates.ToList(),
                People = _personContext.People.ToList()
            };

            return View(model);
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
        public IActionResult AddPerson(PersonCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // Reload dropdowns
                model.Fedstates = _personContext.Fedstates.ToList();
                model.People = _personContext.People.ToList();
                TempData["success"] = $"Die Person {model.Person.FirstName} {model.Person.LastName} wurde nicht angelegt.";
            }

            // 1. Link address to person
            if (model.Adress != null)
            {
                _personContext.Adresses.Add(model.Adress);
                _personContext.SaveChanges(); // get AdressId
            }

            model.Person.AdressId = model.Adress?.AdressId;
            model.Person.Adress = model.Adress;

            // 2. Save Person
            _personContext.People.Add(model.Person);
            _personContext.SaveChanges(); // get PersonId

            // 3. Link appointment to person if there is a title
            if (model.Appointment != null && !string.IsNullOrEmpty(model.Appointment.Title))
            {
                model.Appointment.PersonId = model.Person.PersonId;
                _personContext.Appointments.Add(model.Appointment);
                _personContext.SaveChanges();
            }

            TempData["success"] = $"Die Person {model.Person.FirstName} {model.Person.LastName} wurde angelegt.";

            return RedirectToAction("Person");
        }




        // GET: Show edit form
        // GET: Edit
        public IActionResult EditPerson(int id)
        {
            var person = _personContext.People
                .Include(p => p.Adress) // OK
                .FirstOrDefault(p => p.PersonId == id);

            var appointment = _personContext.Appointments
                .FirstOrDefault(a => a.PersonId == id);

            if (person == null) return NotFound();

            var model = new PersonCreateViewModel
            {
                Person = person,
                Adress = person.Adress ?? new Adress(),
                Appointment = appointment ?? new Appointment
                {
                    StartTime = DateTime.Now,
                    EndTime = DateTime.Now.AddHours(1)
                },
                Fedstates = _personContext.Fedstates.ToList(),
                People = _personContext.People.ToList()
            };

            return View(model);
        }
      

        // POST: Save edits
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditPerson(PersonCreateViewModel model)
        {
            // Ensure nested objects exist
            model.Person ??= new Person();
            model.Adress ??= new Adress();
            model.Appointment ??= new Appointment();

            if (!ModelState.IsValid)
            {
                foreach (var kvp in ModelState)
                {
                    var key = kvp.Key;
                    var errors = kvp.Value.Errors;
                    foreach (var err in errors)
                    {
                        Console.WriteLine($"Key: {key}, Error: {err.ErrorMessage}");
                    }
                }
            }

            // Update or add address
            if (model.Adress != null)
            {
                if (model.Adress.AdressId > 0)
                    _personContext.Adresses.Update(model.Adress);
                else
                    _personContext.Adresses.Add(model.Adress);

                _personContext.SaveChanges();
                model.Person.AdressId = model.Adress.AdressId;
                model.Person.Adress = model.Adress;
            }

            // Update person
            _personContext.People.Update(model.Person);
            _personContext.SaveChanges();

            // Update or add appointment
            if (model.Appointment != null && !string.IsNullOrEmpty(model.Appointment.Title))
            {
                model.Appointment.PersonId = model.Person.PersonId;

                if (model.Appointment.AppId > 0) // now this works
                    _personContext.Appointments.Update(model.Appointment);
                else
                    _personContext.Appointments.Add(model.Appointment);

                _personContext.SaveChanges();
            }

            TempData["success"] = $"Die Person {model.Person.FirstName} {model.Person.LastName} wurde aktualisiert.";

            return RedirectToAction("Person");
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
                TempData["error"] = "Person nicht gefunden.";
                return RedirectToAction("Person");
            }

            try
            {
                // Remove associated appointment if it exists
                var appointment = _personContext.Appointments
                                                .FirstOrDefault(a => a.PersonId == id);
                if (appointment != null)
                {
                    _personContext.Appointments.Remove(appointment);
                }

                // Remove address if it exists
                if (person.Adress != null)
                {
                    _personContext.Adresses.Remove(person.Adress);
                }

                // Remove the person
                _personContext.People.Remove(person);

                // Save all changes at once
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