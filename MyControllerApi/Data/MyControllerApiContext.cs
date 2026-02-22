using Microsoft.EntityFrameworkCore;
using MyControllerApi.Models;

namespace MyControllerApi.Data;

public class MyControllerApiContext: DbContext
{
    public MyControllerApiContext(DbContextOptions<MyControllerApiContext> options): base(options){}

    private static readonly List<Book> books = Enumerable.Range(1, 10).Select(index => new Book
    {
        Id = index,
        Title = $"The book {index}",
        Author = "Maksim Li",
        YearPublished = 2021
    }).ToList();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Book>().HasData(books);
    }
    public DbSet<Book> Books { get; set; }
}


