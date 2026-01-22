using Microsoft.AspNetCore.Mvc;
using ELOHotel.Data;
using ELOHotel.Models;

namespace ELOHotel.Controllers
{
    public class CheckInController : Controller
    {
        private readonly HotelDbContext _context;

        public CheckInController(HotelDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Proses(CheckIn data)
        {
            data.Harga = data.TipeKamar == "Standar" ? 200000 : 300000;
            data.IsCheckedOut = false;

            _context.CheckIns.Add(data);
            _context.SaveChanges();

            return RedirectToAction("Menu", "Home");
        }


    }
}
