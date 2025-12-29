using Microsoft.EntityFrameworkCore;
using my_books_dotnet_ef.Data;

namespace my_books_dotnet_ef.Data.Models
{
    public static class AppDbInitializer
    {
        public static void Seed(WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            context.Database.Migrate();

            Console.WriteLine("DB: " + context.Database.GetDbConnection().Database);
            Console.WriteLine("Conn: " + context.Database.GetDbConnection().ConnectionString);
            Console.WriteLine("Books count before seed: " + context.Books.Count());

            if (!context.Books.Any())
            {
                context.Books.AddRange(
                    new Book { Name = "Atomic Habits",  Rating = 5, IsRead = true, DateAdded = DateTime.UtcNow },
                    new Book { Name = "Deep Work",Rating = 5, IsRead = false, DateAdded = DateTime.UtcNow },
                    new Book { Name = "Sapiens", Rating = 5, IsRead = false, DateAdded = DateTime.UtcNow },
                    new Book { Name = "The Alchemist",  Rating = 4, IsRead = true, DateAdded = DateTime.UtcNow },
                    new Book { Name = "Ikigai", Rating = 4, IsRead = false, DateAdded = DateTime.UtcNow },
                    new Book { Name = "Psychology of Money",  Rating = 5, IsRead = true, DateAdded = DateTime.UtcNow },
                    new Book { Name = "Clean Code", Rating = 5, IsRead = false, DateAdded = DateTime.UtcNow }
                );

                context.SaveChanges();
                Console.WriteLine("Seed complete. Books count after seed: " + context.Books.Count());
            }
            else
            {
                Console.WriteLine("Seed skipped (Books already exists).");
            }
        }
    }
}
