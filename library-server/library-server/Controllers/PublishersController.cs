using library_server.Data;
using library_server.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace library_server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PublishersController(LibraryDbContext db) : ControllerBase
    {
        [HttpGet] public Task<List<Publisher>> GetAll() => db.Publishers.OrderBy(x => x.PublisherName).ToListAsync();
        [HttpPost] public async Task<IActionResult> Create(Publisher item) { db.Publishers.Add(item); await db.SaveChangesAsync(); return Ok(item); }
        [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) { var item = await db.Publishers.FindAsync(id); if (item is null) return NotFound(); if (await db.Books.AnyAsync(b => b.PublisherID == id)) return Conflict(new { message = "Bu yayınevine bağlı kitaplar var." }); db.Publishers.Remove(item); await db.SaveChangesAsync(); return NoContent(); }
    }

}
