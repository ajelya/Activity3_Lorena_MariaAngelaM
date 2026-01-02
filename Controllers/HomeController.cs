using System.Diagnostics;
using Activity3_Lorena__Maria_Angela_M_.Models;
using Microsoft.AspNetCore.Mvc;

namespace Activity3_Lorena__Maria_Angela_M_.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        // Homepage → Essentials
        public IActionResult Index()
        {
            return View("Essentials");
        }

        // Optional: allows /Home/Essentials
        public IActionResult Essentials()
        {
            return View("Essentials");
        }

        public IActionResult Skincare()
        {
            return View();
        }

        public IActionResult Makeup()
        {
            return View();
        }

        public IActionResult Haircare()
        {
            return View();
        }

        public IActionResult Bodycare()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}

