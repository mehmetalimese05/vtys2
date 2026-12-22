using library_server.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace library_server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController(LibraryDbContext db) : ControllerBase
    {
        [HttpGet("summary")] public async Task<IActionResult> Summary() { var today = DateTime.Today; var monthStart = new DateTime(today.Year, today.Month, 1); return Ok(new { LoansThisMonth = await db.Loans.CountAsync(l => l.LoanDate >= monthStart), ActiveLoans = await db.Loans.CountAsync(l => l.Status == "Borrowed"), OverdueBooks = await db.Loans.CountAsync(l => l.Status == "Borrowed" && l.DueDate < today), TotalOutstandingFines = await db.Users.Where(u => u.Role == "Student").SumAsync(u => (decimal?)u.FineBalance) ?? 0, TotalInventory = await db.Books.SumAsync(b => (int?)b.TotalCopies) ?? 0, CopiesOnShelf = await db.Books.SumAsync(b => (int?)b.AvailableCopies) ?? 0 }); }
        [HttpGet("most-borrowed")] public async Task<IActionResult> MostBorrowed() => Ok(await db.Loans.GroupBy(l => new { l.BookID, l.Book.Title, l.Book.ISBN, l.Book.Author.AuthorName, l.Book.Category.CategoryName }).Select(g => new { g.Key.ISBN, g.Key.Title, g.Key.AuthorName, g.Key.CategoryName, LoanCount = g.Count() }).OrderByDescending(x => x.LoanCount).ThenBy(x => x.Title).Take(10).ToListAsync());
        [HttpGet("never-borrowed")] public async Task<IActionResult> NeverBorrowed() => Ok(await db.Books.Where(b => !b.Loans.Any()).Select(b => new { b.ISBN, b.Title }).ToListAsync());
    }

}
