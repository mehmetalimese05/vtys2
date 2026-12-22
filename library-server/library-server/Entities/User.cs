using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace library_server.Entities;
[Table("Users", Schema = "dbo")]
public class User {
 [Key] public int UserID { get; set; }
 [MaxLength(20)] public string? StudentNo { get; set; }
 [Required, MaxLength(50)] public string FirstName { get; set; } = "";
 [Required, MaxLength(50)] public string LastName { get; set; } = "";
 [Required, MaxLength(100)] public string Email { get; set; } = "";
 [MaxLength(20)] public string? Phone { get; set; }
 [Required] public byte[] PasswordHash { get; set; } = [];
 [Required, MaxLength(10)] public string Role { get; set; } = "Student";
 [Column(TypeName="decimal(10,2)")] public decimal FineBalance { get; set; }
 public ICollection<Loan> Loans { get; set; } = new List<Loan>();
}
