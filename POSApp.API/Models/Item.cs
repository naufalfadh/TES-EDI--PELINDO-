namespace POSApp.API.Models
{
    public class Item
    {
        public int Id { get; set; }
        public string NamaBarang { get; set; } = string.Empty;
        public decimal Harga { get; set; }
        public int Stok { get; set; }
        public string Kategori { get; set; } = string.Empty; // Makanan/Minuman/Lainnya
        public string? GambarUrl { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
