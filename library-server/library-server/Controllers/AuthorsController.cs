using library_server.Data;
using library_server.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace library_server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthorsController(LibraryDbContext db) : ControllerBase
    {
        [HttpGet] public Task<List<Author>> GetAll() => db.Authors.OrderBy(x => x.AuthorName).ToListAsync();
        [HttpPost] public async Task<IActionResult> Create(Author item) { 
            db.Authors.Add(item); await db.SaveChangesAsync(); 
            return CreatedAtAction(nameof(GetAll), new { id = item.AuthorID }, item); 
        }
        [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) 
        { 
            var item = await db.Authors.FindAsync(id); 
            if (item is null) return NotFound(); 
            if (await db.Books.AnyAsync(b => b.AuthorID == id)) return Conflict(new { message = "Bu yazara bağlı kitaplar var." }); 
            db.Authors.Remove(item); 
            await db.SaveChangesAsync(); 
            return NoContent(); 
        }
    }

}
