using Microsoft.AspNetCore.Mvc;

namespace ELOHotel.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Menu()
        {
            return View();
        }
    }
}
