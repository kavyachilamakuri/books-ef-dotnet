namespace my_books_dotnet_ef.Data
{
    public class AuthorVM
    {
        public string FullName { get; set; }=String.Empty;

    }
    public class AuthorWithBooksVM
    {
        public string FullName { get; set; } = String.Empty;
        public List<string> Books { get; set; }

    }
}
