using Microsoft.AspNetCore.Mvc;

namespace ELOHotel.Controllers
{
    public class LoginController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Masuk()
        {
            return RedirectToAction("Menu", "Home");
        }
    }
}
