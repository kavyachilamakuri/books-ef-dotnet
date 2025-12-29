namespace my_books_dotnet_ef.Data.Models
{
    public class Author:AuthorVM
    {
        public int Id { get; set; }
        //Navigation Props
        public List<Book_Author> Book_Authors { get; set; }
    }
}
