namespace POSApp.API.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public int ItemId { get; set; }
        public Item? Item { get; set; }
        public int JumlahItem { get; set; }
        public decimal HargaPerItem { get; set; }
        public decimal TotalHarga { get; set; }
        public string Kategori { get; set; } = string.Empty;
        public DateTime TanggalTransaksi { get; set; } = DateTime.Now;
    }
}
