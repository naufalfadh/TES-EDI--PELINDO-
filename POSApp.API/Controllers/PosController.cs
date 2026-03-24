using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POSApp.API.Models;   
using POSApp.API.DTOs;

[ApiController]
[Route("api/pos")]
[Authorize]
public class PosController : ControllerBase
{
    private readonly AppDbContext _db;

    public PosController(AppDbContext db) => _db = db;

    [HttpPost("transactions")]
    public async Task<IActionResult> CreateTransaction(
        [FromBody] TransactionDto dto)
    {
        var item = await _db.Items.FindAsync(dto.ItemId);
        if (item == null) return NotFound("Item tidak ditemukan");

        if (item.Stok < dto.JumlahItem)
            return BadRequest(new
            {
                message = $"Stok tidak cukup. Stok tersedia: {item.Stok}"
            });

        var transaction = new Transaction
        {
            ItemId = item.Id,
            JumlahItem = dto.JumlahItem,
            HargaPerItem = item.Harga,
            TotalHarga = item.Harga * dto.JumlahItem,
            Kategori = item.Kategori
        };

        item.Stok -= dto.JumlahItem;

        _db.Transactions.Add(transaction);
        await _db.SaveChangesAsync();
        return Ok(transaction);
    }

    [HttpGet("transactions")]
    public IActionResult GetTransactions() =>
        Ok(_db.Transactions.Include(t => t.Item).ToList());

    [HttpGet("reports")]
    public IActionResult GetReports() =>
        Ok(_db.Transactions
            .Include(t => t.Item)
            .Select(t => new {
                t.Id,
                t.TanggalTransaksi,
                NamaItem = t.Item!.NamaBarang,
                t.Kategori,
                t.JumlahItem,
                t.HargaPerItem,
                t.TotalHarga
            }).ToList());
}