using System.Diagnostics;
using System.Net;
using CookieMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace CookieMVC.Controllers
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
            Cookie c = new Cookie("Chocolate Chip", "A delicious chocolate chip cookie", 10, "Chocolate");
            ViewBag.Cookie = c.ToString();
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
