using System;
namespace LibraryEf.Models
{
    class Category
    {
        public int Id{get; set;}
        public string Name{get; set;} = "";
        public List <Book> Books {get; set;} = new();
    }
}