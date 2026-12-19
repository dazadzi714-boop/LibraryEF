using System;
using Npgsql.Replication;
namespace LibraryEf.Models
{
    class Author
    {
        public int Id {get; set;}
        public string Name {get; set;} = "";
        public List <Book> Books{get; set;} = new();

        
    }
}