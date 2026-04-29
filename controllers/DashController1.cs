using Microsoft.AspNetCore.Mvc;

namespace themeimplementation.controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View("Dash_index");
        }
    }
}