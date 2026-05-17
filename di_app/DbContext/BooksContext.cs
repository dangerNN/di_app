using di_app.Models;
using Microsoft.EntityFrameworkCore;
public class BooksContext : DbContext 
{ 
    public DbSet<Book> Books { get; set; }
    public DbSet<Student> Students { get; set; }
    override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder) 
    { 
        optionsBuilder.UseSqlServer("Server=WIN-8G40ARFN4JP\\DANGERNN;Database=InitBooksDB;Trusted_Connection=True;TrustServerCertificate=True;");
    }
}