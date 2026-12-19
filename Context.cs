using System;
using Microsoft.EntityFrameworkCore;
using LibraryEf.Models;
namespace LibraryEf.Data
{
    class LibraryDbContext : DbContext
    {
        public DbSet<Author> Authors{get; set;}
        public DbSet<Category> Categories {get; set;}
        public DbSet<Book> Books {get; set;}

        protected override void OnConfiguring(DbContextOptionsBuilder option)
        {
            option.UseNpgsql("Host=localhost;Port=5432;Database=library;Username=postgres;Password=220122");
        }
    }
}