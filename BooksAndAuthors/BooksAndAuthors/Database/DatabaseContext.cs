using System;
using Microsoft.EntityFrameworkCore;

namespace BooksAndAuthors.Database
{
	public class DatabaseContext : DbContext
	{
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseInMemoryDatabase(databaseName: "BooksAndAuthors");
        }

        public DbSet<Book> Books { get; set; }

        public DbSet<Author> Authors { get; set; }

    }
}

