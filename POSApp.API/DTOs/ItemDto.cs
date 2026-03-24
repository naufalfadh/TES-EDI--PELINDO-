namespace POSApp.API.DTOs
{
    public class ItemDto
    {
        public string NamaBarang { get; set; } = string.Empty;
        public decimal Harga { get; set; }
        public int StokAwal { get; set; }
        public string Kategori { get; set; } = string.Empty;
        public IFormFile? Gambar { get; set; }
    }
}