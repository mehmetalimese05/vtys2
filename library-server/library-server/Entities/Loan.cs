using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace library_server.Entities;
[Table("Loans", Schema="dbo")]
public class Loan {
 [Key] public int LoanID { get; set; } public int UserID { get; set; } public int BookID { get; set; }
 [Column(TypeName="date")] public DateTime LoanDate { get; set; }
 [Column(TypeName="date")] public DateTime DueDate { get; set; }
 [Column(TypeName="date")] public DateTime? ReturnDate { get; set; }
 [Column(TypeName="decimal(10,2)")] public decimal LateFee { get; set; }
 public byte RenewalCount { get; set; }
 [Required, MaxLength(10)] public string Status { get; set; } = "Borrowed";
 public User User { get; set; } = null!; public Book Book { get; set; } = null!;
}
