using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

// Model class
public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Genre { get; set; } = "";
}

// DbContext class
public class AppDbContext : DbContext
{
    public DbSet<Book> Books { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlServer(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=BookDb;Integrated Security=True");
}

class Program
{
    static void Main()
    {
        using var db = new AppDbContext();
        db.Database.EnsureCreated();

        //  Create
        var book = new Book { Title = "C# Programming", Genre = "Education" };
        db.Books.Add(book);
        db.SaveChanges();
        Console.WriteLine($"Created: Id {book.Id}");

        //  Read
        Console.WriteLine("Books in DB:");
        foreach (var b in db.Books.ToList())
            Console.WriteLine($"- {b.Title} ({b.Genre})");

        //  Update
        var toUpdate = db.Books.FirstOrDefault();
        if (toUpdate != null)
        {
            toUpdate.Title = "Advanced C# Programming";
            db.SaveChanges();
            Console.WriteLine("Book updated.");
        }

        //  Delete
        var toDelete = db.Books.FirstOrDefault();
        if (toDelete != null)
        {
            db.Books.Remove(toDelete);
            db.SaveChanges();
            Console.WriteLine("Book deleted.");
        }
    }
}

