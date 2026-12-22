using library_server.Data;
using library_server.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace library_server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController(LibraryDbContext db) : ControllerBase
    {
        [HttpGet] public Task<List<Category>> GetAll() => db.Categories.OrderBy(x => x.CategoryName).ToListAsync();
        [HttpPost] public async Task<IActionResult> Create(Category item) { db.Categories.Add(item); await db.SaveChangesAsync(); return Ok(item); }
        [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) { var item = await db.Categories.FindAsync(id); if (item is null) return NotFound(); if (await db.Books.AnyAsync(b => b.CategoryID == id)) return Conflict(new { message = "Bu kategoriye bağlı kitaplar var." }); db.Categories.Remove(item); await db.SaveChangesAsync(); return NoContent(); }
    }

}
