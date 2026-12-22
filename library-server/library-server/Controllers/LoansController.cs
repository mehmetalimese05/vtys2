using library_server.DTOs;
using library_server.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace library_server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoansController(ILoanService service) : ControllerBase
    {
        [HttpGet] public async Task<IActionResult> GetAll() => Ok(await service.GetAllAsync());
        [HttpGet("user/{userId:int}")] public async Task<IActionResult> GetUserLoans(int userId) => Ok(await service.GetUserLoansAsync(userId));
        [HttpGet("overdue")] public async Task<IActionResult> GetOverdue() => Ok(await service.GetOverdueAsync());
        [HttpPost("borrow")] public async Task<IActionResult> Borrow(BorrowBookDto dto) { try { return Ok(await service.BorrowAsync(dto.UserID, dto.BookID)); } catch (InvalidOperationException e) { return BadRequest(new { message = e.Message }); } }
        [HttpPost("{loanId:int}/return")] public async Task<IActionResult> Return(int loanId) { try { var r = await service.ReturnAsync(loanId); return Ok(new { r.LateDays, r.Fine }); } catch (InvalidOperationException e) { return BadRequest(new { message = e.Message }); } }
        [HttpPost("{loanId:int}/renew")] public async Task<IActionResult> Renew(int loanId) { try { await service.RenewAsync(loanId); return NoContent(); } catch (InvalidOperationException e) { return BadRequest(new { message = e.Message }); } }
        [HttpPost("user/{userId:int}/pay-fine")] public async Task<IActionResult> PayFine(int userId, PayFineDto dto) { try { return await service.PayFineAsync(userId, dto.Amount) ? NoContent() : NotFound(); } catch (InvalidOperationException e) { return BadRequest(new { message = e.Message }); } }
    }

}
