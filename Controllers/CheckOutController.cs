using Microsoft.AspNetCore.Mvc;
using ELOHotel.Data;
using System;

namespace ELOHotel.Controllers
{
    public class CheckOutController : Controller
    {
        private readonly HotelDbContext _context;

        public CheckOutController(HotelDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Proses(string nik, DateTime now, string metode)
        {
            var data = _context.CheckIns
                .FirstOrDefault(x => x.NIK == nik && x.IsCheckedOut == false);

            if (data == null)
            {
                ViewBag.Error = "NIK YANG ANDA MASUKKAN TIDAK TERDAFTAR";
                return View("Index");
            }

            TimeSpan durasi = now - data.CheckInTime;
            int malam = durasi.TotalHours <= 12 ? 1 : (int)Math.Ceiling(durasi.TotalDays);
            int total = malam * data.Harga;

            data.IsCheckedOut = true;
            _context.SaveChanges();

            ViewBag.Malam = malam;
            ViewBag.Total = total;
            ViewBag.Metode = metode;
            ViewBag.Now = now;

            return View("Struk", data);
        }
    }
}
