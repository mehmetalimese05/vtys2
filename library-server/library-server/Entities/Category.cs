using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace library_server.Entities;
[Table("Categories", Schema="dbo")]
public class Category { [Key] public int CategoryID { get; set; } [Required, MaxLength(100)] public string CategoryName { get; set; } = ""; public ICollection<Book> Books { get; set; } = new List<Book>(); }
