namespace ELOHotel.Models
{
    public class CheckIn
    {
        public int Id { get; set; }
        public string NIK { get; set; }
        public string Nama { get; set; }
        public string TipeKamar { get; set; }
        public int Harga { get; set; }
        public DateTime CheckInTime { get; set; }
        public bool IsCheckedOut { get; set; } = false;
    }
}
