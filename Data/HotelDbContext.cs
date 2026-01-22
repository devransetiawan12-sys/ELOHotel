using Microsoft.EntityFrameworkCore;
using ELOHotel.Models;

namespace ELOHotel.Data
{
    public class HotelDbContext : DbContext
    {
        public HotelDbContext(DbContextOptions<HotelDbContext> options)
            : base(options)
        {
        }

        public DbSet<Kamar> Kamars { get; set; }
        public DbSet<Tamu> Tamu { get; set; }

        public DbSet<CheckIn> CheckIns { get; set; }
    }
}
