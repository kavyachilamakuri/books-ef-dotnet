using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using my_books_dotnet_ef.Data.Models;

namespace my_books_dotnet_ef.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> contextOptions):base(contextOptions)
        {
            //Console.WriteLine(contextOptions);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //base.OnModelCreating(modelBuilder);
            //One book has many authors
            modelBuilder.Entity<Book_Author>().HasOne(b => b.Book).WithMany(a => a.Book_Authors).HasForeignKey(b1 => b1.BookId);
            //One author can write many books
            modelBuilder.Entity<Book_Author>().HasOne(b => b.Author).WithMany(a => a.Book_Authors).HasForeignKey(b1 => b1.AuthorId);


        }
        public DbSet<Book> Books { get; set; }
        public DbSet<Publisher> Publishers { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Book_Author> Book_Authors { get; set; }



    }
}
