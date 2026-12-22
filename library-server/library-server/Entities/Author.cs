using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace library_server.Entities;
[Table("Authors", Schema="dbo")]
public class Author 
{ 
    [Key] public int AuthorID { get; set; } 
    [Required, MaxLength(100)] public string AuthorName { get; set; } = ""; 
    public ICollection<Book> Books { get; set; } = new List<Book>(); 
}
