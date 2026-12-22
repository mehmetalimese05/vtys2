using library_server.Entities;
using Microsoft.EntityFrameworkCore;

namespace library_server.Data;
public class LibraryDbContext(DbContextOptions<LibraryDbContext> options) : DbContext(options) {
 public DbSet<User> Users => Set<User>(); public DbSet<Author> Authors => Set<Author>();
 public DbSet<Category> Categories => Set<Category>(); public DbSet<Publisher> Publishers => Set<Publisher>();
 public DbSet<Book> Books => Set<Book>(); public DbSet<Loan> Loans => Set<Loan>();
 protected override void OnModelCreating(ModelBuilder modelBuilder) {
  base.OnModelCreating(modelBuilder);
  modelBuilder.Entity<User>().HasIndex(x=>x.Email).IsUnique();
  modelBuilder.Entity<User>().HasIndex(x=>x.StudentNo).IsUnique().HasFilter("[StudentNo] IS NOT NULL");
  modelBuilder.Entity<Category>().HasIndex(x=>x.CategoryName).IsUnique();
  modelBuilder.Entity<Publisher>().HasIndex(x=>x.PublisherName).IsUnique();
  modelBuilder.Entity<Book>().HasIndex(x=>x.ISBN).IsUnique();
  modelBuilder.Entity<Book>().HasOne(x=>x.Category).WithMany(x=>x.Books).HasForeignKey(x=>x.CategoryID).OnDelete(DeleteBehavior.Restrict);
  modelBuilder.Entity<Book>().HasOne(x=>x.Author).WithMany(x=>x.Books).HasForeignKey(x=>x.AuthorID).OnDelete(DeleteBehavior.Restrict);
  modelBuilder.Entity<Book>().HasOne(x=>x.Publisher).WithMany(x=>x.Books).HasForeignKey(x=>x.PublisherID).OnDelete(DeleteBehavior.Restrict);
  modelBuilder.Entity<Loan>().HasOne(x=>x.User).WithMany(x=>x.Loans).HasForeignKey(x=>x.UserID).OnDelete(DeleteBehavior.Restrict);
  modelBuilder.Entity<Loan>().HasOne(x=>x.Book).WithMany(x=>x.Loans).HasForeignKey(x=>x.BookID).OnDelete(DeleteBehavior.Restrict);
  modelBuilder.Entity<Book>().ToTable(t=>t.HasCheckConstraint("CK_Books_Total", "TotalCopies >= 0"));
  modelBuilder.Entity<Book>().ToTable(t=>t.HasCheckConstraint("CK_Books_Available", "AvailableCopies >= 0 AND AvailableCopies <= TotalCopies"));
 }
}
