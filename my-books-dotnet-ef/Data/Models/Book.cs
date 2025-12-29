namespace my_books_dotnet_ef.Data.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int? Rating { get; set; }
        public bool IsRead { get; set; }
        public string? Genre { get; set; }
        public string? CoverURL { get; set; }
        public DateTime? DateAdded { get; set; }
        public DateTime? DateRead { get; set; }

        public int PublisherId { get; set; }
        public Publisher Publisher { get; set; } = null!;

        public List<Book_Author> Book_Authors { get; set; } = new();
    }

}
