namespace my_books_dotnet_ef.Data
{
    public class PublisherVM
    {
        public string Publishername { get; set; }
    }
    public class PublisherWithBooksAndAuthorsVM
    {
        public string Publishername { get; set; }
      public List<BookAuthorsVm> BookAuthors { get; set; }
    }
    public class BookAuthorsVm
    {
        public string BookName { get; set; }
        public List<string> AuthorNames { get; set; }
    }
}
