using my_books_dotnet_ef.Data.Models;
using System.Threading;

namespace my_books_dotnet_ef.Data.Services
{
    public class BooksService
    {
        private AppDbContext _appDbContext;
        public BooksService(AppDbContext appDbContext)
        {
            this._appDbContext = appDbContext;
        }
        public void AddBookWithAuthors(BookVM book)
        {
            try
            {
                var _book = new Book()
                {
                    Name = book.Name,
                    CoverURL = book.CoverURL,
                    DateAdded = book.DateRead,
                    DateRead = book.DateRead,
                    Description = book.Description,
                    Genre = book.Genre,
                    IsRead = book.IsRead,
                    Rating = book.Rating,
                    PublisherId = book.PublisherId,
                };

                _appDbContext.Books.Add(_book);
                _appDbContext.SaveChanges();

                foreach (var id in book.AuthorIds)
                {
                    var _book_author = new Book_Author()
                    {
                        BookId = _book.Id,
                        AuthorId = id,
                    };
                    _appDbContext.Book_Authors.Add(_book_author);
                    _appDbContext.SaveChanges();
                }
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException ex)
            {
                var msg = ex.InnerException?.Message ?? ex.Message;

                if (msg.Contains("FK_Books_Publishers_PublisherId"))
                    throw new Exception($"Invalid PublisherId: {book.PublisherId}. Publisher not found.");

                if (msg.Contains("FK_Book_Authors_Authors_AuthorId") || msg.Contains("FK_BookAuthors_Authors_AuthorId") || msg.Contains("FK_Book_Authors_AuthorId"))
                    throw new Exception("One or more AuthorIds do not exist.");

                throw new Exception("Database update failed: " + msg);
            }
            catch (InvalidOperationException ex)
            {
                throw new Exception("Invalid request data: " + ex.Message);
            }
            catch (Exception ex)
            {
                throw new Exception("Unexpected error: " + ex.Message);
            }
        }

        public List<Book> GetBooks()
        {
            List<Book> books = new List<Book>();

            books = _appDbContext.Books.ToList();
            return books;
        }
        public BookWithAuthorsVM GetBookById(int id)
        {
            var bookWithAuthors = _appDbContext.Books.Where(n=>n.Id==id).Select(book=>new BookWithAuthorsVM()
            {
                Name = book.Name,
                CoverURL = book.CoverURL,
                //DateAdded = book.DateRead,
                DateRead = book.DateRead,
                Description = book.Description,
                Genre = book.Genre,
                IsRead = book.IsRead,
                Rating = book.Rating,
                //AuthorIds = book.AuthorIds,
                Publishername=book.Publisher.Publishername,
                AuthorNames=book.Book_Authors.Select(z=>z.Author.FullName).ToList(),
            }).FirstOrDefault();
            return bookWithAuthors;
        }
        public Book UpdateBookService(int id, BookVM bookVM)
        {
            var book = _appDbContext.Books.FirstOrDefault(a=>a.Id==id);
            if (book != null)
            {
                //book.Author = bookVM.Author;
                book.Name = bookVM.Name;
                book.CoverURL = bookVM.CoverURL;
                book.DateAdded = bookVM.DateRead;
                book.DateRead = bookVM.DateRead;
                book.Description = bookVM.Description;
                book.Genre = bookVM.Genre;
                book.IsRead = bookVM.IsRead;
                book.Rating = bookVM.Rating;
                _appDbContext.SaveChanges();

            }
            return book;


        }
        public void DeleteBookService(int id)
        {
            var book = _appDbContext.Books.FirstOrDefault(x=>x.Id==id);
            if (book != null)
            {
                _appDbContext.Books.Remove(book);
                _appDbContext.SaveChanges();

            }
        }
    }
}
