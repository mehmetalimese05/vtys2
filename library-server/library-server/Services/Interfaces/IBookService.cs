using library_server.Entities;
using library_server.DTOs;
namespace library_server.Services.Interfaces;
public interface IBookService { Task<List<Book>> GetAllAsync(string? search); Task<Book?> GetByIdAsync(int id); Task<Book> CreateAsync(BookCreateDto dto); Task<bool> UpdateAsync(int id, BookCreateDto dto); Task<bool> DeleteAsync(int id); }
