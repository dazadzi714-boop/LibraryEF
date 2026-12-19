using System;
using LibraryEf.Data;
using LibraryEf.Models;
using Microsoft.EntityFrameworkCore;

class Program
{
    static void Main()
    {
        var context = new LibraryDbContext();
        var writer = new Author();
        writer.Name = "Александр Сергеевич Пушкин";
        var Classic = new Category{Name = "Классика"};
        writer.Books = new List<Book>();
        var book = new Book{Title = "Евгений Онегин", Author = writer,  Category = Classic,  Price = 600m };
        Classic.Books.Add(book);
        writer.Books.Add(book);
        
        var book1 = new Book{Title = "У лукоморья дуб зеленый", Author = writer, Category = Classic, Price = 400m};
        context.Authors.Add(writer);
        context.Books.Add(book);
        context.Books.Add(book1);
        context.Categories.Add(Classic);
        context.SaveChanges();
        var list = context.Books.Include(A => A.Author).ToList<Book>();
        foreach(var ptr in list)
        {
            ptr.DisplayInfo();
        }
    }
}