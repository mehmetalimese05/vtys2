namespace library_server.DTOs;
public record BookCreateDto(string ISBN, string Title, short? PublicationYear, int? PageCount, int TotalCopies, int CategoryID, int AuthorID, int? PublisherID);
public record BorrowBookDto(int UserID, int BookID);
public record PayFineDto(decimal Amount);
public record CreateUserDto(string? StudentNo, string FirstName, string LastName, string Email, string? Phone, string Password, string Role);
