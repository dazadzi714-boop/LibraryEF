using System;
using LibraryEf.Data;
using LibraryEf.Models;
using Microsoft.EntityFrameworkCore;

class Program
{
    static void BooksAdd()
    {
       using var LibraryContext = new LibraryDbContext();
        Console.WriteLine("Введите название книги");
        var bookName = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(bookName))
        {
            Console.WriteLine("Введите корректное имя книги");
            return;
        }
        if (LibraryContext.Books.Any(n => n.Title == bookName))
        {
            Console.WriteLine("Такая книга уже присуствует в базе данных");
        }
        else
        {
            Console.WriteLine("Введите автора этой книги");
            var authorName = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(authorName))
            {
                Console.WriteLine("Введите корректное имя автора");
            }
            else
            {
                Author? author = null;
                if (LibraryContext.Authors.Any(a => a.Name == authorName))
                {
                    author = LibraryContext.Authors.FirstOrDefault(a => a.Name == authorName);
                }
                else
                {
                    author = new Author { Name = authorName };
                }
                Console.WriteLine("Введите цену книги");
                var price = Convert.ToDecimal(Console.ReadLine());
                Console.WriteLine("Какой жанр у книги?");
                var userCategory = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(userCategory))
                {
                    Console.WriteLine("Введите корректные данные");
                    return;;
                }
                else
                {
                    Category category;
                    if (LibraryContext.Categories.Any(c => c.Name == userCategory))
                    {
                        category = LibraryContext.Categories.FirstOrDefault(c => c.Name == userCategory);
                    }
                    else
                    {
                        category = new Category { Name = userCategory };
                    }
                    var NewBook = Book.AddBook(bookName!, price, author!, category);

                    LibraryContext.Books.Add(NewBook);
                    LibraryContext.SaveChanges();
                }
            }
        }
    }

    public static void Info()
    {
       using var LibraryContext = new LibraryDbContext();
        var booksList = LibraryContext.Books.Include(a => a.Author).Include(c => c.Category).ToList();
        foreach (var book in booksList)
        {
            book.DisplayInfo();
        }
    }

    public static void PriceUpdate()
    {
      using  var LibraryContext = new LibraryDbContext();
        Console.WriteLine("Введите название книги");
        var updateName = Console.ReadLine();
        if (LibraryContext.Books.Any(b => b.Title == updateName))
        {
            Book? updBook = LibraryContext.Books.FirstOrDefault(f => f.Title == updateName);
            Console.WriteLine("Введите новую цену");
            var newPrice = Convert.ToDecimal(Console.ReadLine());
            updBook.Price = newPrice;
            LibraryContext.SaveChanges();
        }
        else
        {
            Console.WriteLine("Книга отсутсвует в базе");
        }
    }

    public static void BookRemove()
    {
         using var LibraryContext = new LibraryDbContext();
         Console.WriteLine("Введите название книги");
         var book = Console.ReadLine();
         if(LibraryContext.Books.Any(b => b.Title == book))
        {
            var remove = LibraryContext.Books.FirstOrDefault(f => f.Title == book);
            LibraryContext.Remove(remove);
            LibraryContext.SaveChanges();
        }
        else
        {
            Console.WriteLine("Книга отстутсвует в базе");
        }
            
        
    }

    static void Main()
    {
       
        while (true)
        {
            Console.WriteLine("Выберите опцию:\n 1) Добавить книгу\n 2) Показать все книги\n 3) Изменить цену книги\n 4) Удалить книгу\n 0) Выход");
            try
            {
                var userChoice = Convert.ToByte(Console.ReadLine());
                if (userChoice == 1)
                {
                    Program.BooksAdd();
                }
                if (userChoice == 2)
                {
                    Program.Info();
                }
                if (userChoice == 3)
                {
                    Program.PriceUpdate();
                }
                if(userChoice == 4)
                {
                    Program.BookRemove();
                }
                if(userChoice == 0)
                {
                    break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }
    }
}