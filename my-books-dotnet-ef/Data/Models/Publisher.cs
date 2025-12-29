using System.Security.Cryptography.X509Certificates;

namespace my_books_dotnet_ef.Data.Models
{
    public class Publisher: PublisherVM
    {
        public int Id { get; set; }
        //public string Publishername { get; set; }
        public List<Book> Books { get; set; }
    }
}
