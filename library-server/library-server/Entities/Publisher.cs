using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace library_server.Entities;
[Table("Publishers", Schema="dbo")]
public class Publisher { [Key] public int PublisherID { get; set; } [Required, MaxLength(100)] public string PublisherName { get; set; } = ""; public ICollection<Book> Books { get; set; } = new List<Book>(); }
