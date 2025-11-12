using Microsoft.AspNetCore.Mvc;

namespace MuniLink.Controllers
{
    public class HomeController : Controller
    {
        // Main homepage
        public IActionResult Index()
        {
            return View();
        }

        // Under construction page for disabled features
        public IActionResult UnderConstruction()
        {
            return View();
        }
    }
}
