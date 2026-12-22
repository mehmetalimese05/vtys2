using library_server.Data;
using library_server.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace library_server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController(LibraryDbContext db) : ControllerBase
    {
        [HttpGet] public async Task<IActionResult> GetAll() => Ok(await db.Users.Select(u => new { u.UserID, u.StudentNo, u.FirstName, u.LastName, u.Email, u.Phone, u.Role, u.FineBalance }).ToListAsync());
        [HttpGet("{id:int}")] public async Task<IActionResult> Get(int id) { var u = await db.Users.Where(x => x.UserID == id).Select(x => new { x.UserID, x.StudentNo, x.FirstName, x.LastName, x.Email, x.Phone, x.Role, x.FineBalance }).FirstOrDefaultAsync(); return u is null ? NotFound() : Ok(u); }
        [HttpPost] public async Task<IActionResult> Create(CreateUserRequest dto) { if (!new[] { "Admin", "Librarian", "Student" }.Contains(dto.Role)) return BadRequest(new { message = "Geçersiz rol." }); var hash = SHA256.HashData(Encoding.UTF8.GetBytes(dto.Password)); var u = new User { StudentNo = dto.StudentNo, FirstName = dto.FirstName, LastName = dto.LastName, Email = dto.Email, Phone = dto.Phone, PasswordHash = hash, Role = dto.Role }; db.Users.Add(u); await db.SaveChangesAsync(); return Ok(new { u.UserID, u.StudentNo, u.FirstName, u.LastName, u.Email, u.Role }); }
        public record CreateUserRequest(string? StudentNo, string FirstName, string LastName, string Email, string? Phone, string Password, string Role);
    }

}
