
using Microsoft.AspNetCore.Mvc;

namespace themeimplementation.controllers
{
    public class HomeController : Controller
    {
        public IActionResult  Index()
        {
            return View();
        }
        public IActionResult Contact()
        {
            return View();
        }
        public IActionResult About()
        {
            return View();
        }
    }
}
