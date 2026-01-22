using Microsoft.AspNetCore.Mvc;
using ELOHotel.Data;
using System;
using System.Linq;
using System.ComponentModel.Design;

namespace ELOHotel.Controllers
{
    public class DataCheckInController : Controller
    {
        private readonly HotelDbContext _context;

        public DataCheckInController(HotelDbContext context)
        {
            _context = context;
        }

        // GET: /DataCheckIn
        public IActionResult Index()
        {
            return View();
        }

        // POST: /DataCheckIn/Cek
        [HttpPost]
        public IActionResult Cek(string nik, DateTime now)
        {
            if (string.IsNullOrEmpty(nik))
            {
                ViewBag.Error = "NIK TIDAK BOLEH KOSONG";
                return View("Index");
            }

            var data = _context.CheckIns
                .FirstOrDefault(x => x.NIK == nik && x.IsCheckedOut == false);

            if (data == null)
            {
                ViewBag.Error = "NIK YANG ANDA MASUKKAN TIDAK TERDAFTAR ATAU SUDAH CHECK OUT";
                return View("Index");
            }

            // hitung durasi
            TimeSpan durasi = now - data.CheckInTime;

            if (durasi.TotalMinutes < 0)
            {
                ViewBag.Error = "WAKTU TIDAK VALID";
                return View("Index");
            }

            int malam = durasi.TotalHours <= 12
                ? 1
                : (int)Math.Ceiling(durasi.TotalDays);

            ViewBag.Malam = malam;
            ViewBag.Total = malam * data.Harga;
            ViewBag.Now = now;

            return View("Detail", data);
        }
    }
}
