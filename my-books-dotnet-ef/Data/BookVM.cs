namespace my_books_dotnet_ef.Data
{
    public class BookVM
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int? Rating { get; set; }
        public bool IsRead { get; set; }
        public string? Genre { get; set; }
        public string? CoverURL { get; set; }
        public DateTime? DateRead { get; set; }
        public int PublisherId { get; set; }
        public List<int> AuthorIds { get; set; } = new();
        public DateTime? DateAdded { get; set; }
        //public DateTime? DateAdded { get; set; }

    }
    public class BookWithAuthorsVM
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int? Rating { get; set; }
        public bool IsRead { get; set; }
        public string? Genre { get; set; }
        public string? CoverURL { get; set; }
        public DateTime? DateRead { get; set; }
        public string Publishername { get; set; }
        public List<string> AuthorNames { get; set; } = new();
    }

}
