using library_server.Entities;
namespace library_server.Services.Interfaces;
public interface ILoanService { Task<List<Loan>> GetAllAsync(); Task<List<Loan>> GetUserLoansAsync(int userId); Task<Loan> BorrowAsync(int userId, int bookId); Task<(int LateDays, decimal Fine)> ReturnAsync(int loanId); Task<bool> RenewAsync(int loanId); Task<bool> PayFineAsync(int userId, decimal amount); Task<List<object>> GetOverdueAsync(); }
