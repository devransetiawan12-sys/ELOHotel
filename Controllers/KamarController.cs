using Microsoft.AspNetCore.Mvc;

namespace ELOHotel.Controllers
{
    public class KamarController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Standar()
        {
            return View();
        }

        public IActionResult Mewah()
        {
            return View();
        }
    }
}
