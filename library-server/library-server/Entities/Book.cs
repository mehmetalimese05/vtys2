using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace library_server.Entities;
[Table("Books", Schema="dbo")]
public class Book {
 [Key] public int BookID { get; set; }
 [Required, MaxLength(17)] public string ISBN { get; set; } = "";
 [Required, MaxLength(200)] public string Title { get; set; } = "";
 public short? PublicationYear { get; set; }
 public int? PageCount { get; set; }
 public int TotalCopies { get; set; }
 public int AvailableCopies { get; set; }
 public int CategoryID { get; set; } public int AuthorID { get; set; } public int? PublisherID { get; set; }
 public Category Category { get; set; } = null!; public Author Author { get; set; } = null!; public Publisher? Publisher { get; set; }
 public ICollection<Loan> Loans { get; set; } = new List<Loan>();
}
