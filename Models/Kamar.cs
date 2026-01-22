namespace ELOHotel.Models
{
    public class Kamar
    {
        public int Id { get; set; }
        public string NomorKamar { get; set; } = null!;
        public string Tipe { get; set; } = null!;
        public decimal HargaPerMalam { get; set; }
        public bool Tersedia { get; set; }
    }
}
