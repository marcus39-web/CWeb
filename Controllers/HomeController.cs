using CWeb.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text.Json;

namespace CWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            string pathData = "Data/collection.json";
            var jsonFile = System.IO.File.OpenRead(pathData);
            var items = JsonSerializer.Deserialize < List<PlacesModel>>(jsonFile);
            return View(items);
        }

        public IActionResult Person()
        {
            string pathData = "Data/adresses.json";
            string jsonText = System.IO.File.ReadAllText(pathData, System.Text.Encoding.UTF8);
            var items = JsonSerializer.Deserialize<List<PersonModel>>(jsonText);
            return View(items);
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
