using library_server.DTOs;
using library_server.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace library_server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController(IBookService service) : ControllerBase
    {
        [HttpGet] public async Task<IActionResult> GetAll([FromQuery] string? search) => Ok(await service.GetAllAsync(search));
        [HttpGet("{id:int}")] public async Task<IActionResult> Get(int id) { var b = await service.GetByIdAsync(id); return b is null ? NotFound() : Ok(b); }
        [HttpPost] public async Task<IActionResult> Create(BookCreateDto dto) { try { var b = await service.CreateAsync(dto); return CreatedAtAction(nameof(Get), new { id = b.BookID }, b); } catch (InvalidOperationException e) { return BadRequest(new { message = e.Message }); } }
        [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id, BookCreateDto dto) { try { return await service.UpdateAsync(id, dto) ? NoContent() : NotFound(); } catch (InvalidOperationException e) { return BadRequest(new { message = e.Message }); } }
        [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) { try { return await service.DeleteAsync(id) ? NoContent() : NotFound(); } catch (InvalidOperationException e) { return Conflict(new { message = e.Message }); } }
    }

}
