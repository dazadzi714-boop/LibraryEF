using System;
namespace LibraryEf.Models
{
    class Book
    {
        public int Id {get; set;}
        public string Title{get; set;} = "";
        public decimal Price {get; set;}
        public int AuthorId {get; set;}
        public Author? Author {get; set;} = null;
        public int CategoryId {get; set;}
        public Category? Category {get; set;} = null;

        public static  Book AddBook(string title, decimal price, Author author, Category category)
        {
            var NewBook = new Book {Title = title, Price = price, Author = author, Category = category};
            return NewBook;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Id: {Id}, Title: {Title}, Price: {Price}, Author: {Author!.Name}, Category: {Category!.Name}");
        }
    }
}