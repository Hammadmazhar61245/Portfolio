using System.Diagnostics;
using Lab_No_12.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab_No_12.Controllers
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
            return View("Portfolio");
        }
        public IActionResult Portfolio()
        {
            ViewData["Message"] = "Your Portfolio page description page.";
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        } 

        public IActionResult BioData()
        {
            ViewData["Message"] = "Your Application Description Page:";
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
