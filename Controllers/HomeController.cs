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
            
            return View();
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
