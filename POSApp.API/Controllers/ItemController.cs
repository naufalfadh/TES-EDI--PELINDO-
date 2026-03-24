using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using POSApp.API.Models;
using POSApp.API.DTOs;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/items")]
[Authorize] 
public class ItemsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _env;

    public ItemsController(AppDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    [HttpGet]
    public IActionResult GetAll() => Ok(_db.Items.ToList());

    [HttpGet("stock")]
    public IActionResult GetStock() =>
        Ok(_db.Items.Select(i => new {
            i.Id,
            i.NamaBarang,
            i.Stok,
            i.Kategori,
            i.Harga
        }).ToList());

    [HttpPost]
    public async Task<IActionResult> Create([FromForm] ItemDto dto)
    {
        var item = new Item
        {
            NamaBarang = dto.NamaBarang,
            Harga = dto.Harga,
            Stok = dto.StokAwal,
            Kategori = dto.Kategori
        };

        if (dto.Gambar != null)
        {
            // Gunakan ContentRootPath jika WebRootPath null
            var basePath = _env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot");
            var uploadPath = Path.Combine(basePath, "uploads");
            Directory.CreateDirectory(uploadPath); 

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(dto.Gambar.FileName)}";
            var filePath = Path.Combine(uploadPath, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await dto.Gambar.CopyToAsync(stream);

            item.GambarUrl = $"/uploads/{fileName}";
        }

        _db.Items.Add(item);
        await _db.SaveChangesAsync();
        return Ok(item);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromForm] ItemDto dto)
    {
        var item = await _db.Items.FindAsync(id);
        if (item == null) return NotFound();

        item.NamaBarang = dto.NamaBarang;
        item.Harga = dto.Harga;
        item.Stok = dto.StokAwal;
        item.Kategori = dto.Kategori;

        if (dto.Gambar != null)
        {
            var basePath = _env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot");
            var uploadPath = Path.Combine(basePath, "uploads");
            Directory.CreateDirectory(uploadPath);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(dto.Gambar.FileName)}";
            var filePath = Path.Combine(uploadPath, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await dto.Gambar.CopyToAsync(stream);

            item.GambarUrl = $"/uploads/{fileName}";
        }

        await _db.SaveChangesAsync();
        return Ok(item);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.Items.FindAsync(id);
        if (item == null) return NotFound();
        _db.Items.Remove(item);
        await _db.SaveChangesAsync();
        return Ok(new { message = "Item dihapus" });
    }
}