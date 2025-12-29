using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using my_books_dotnet_ef.Data;
using my_books_dotnet_ef.Data.Models;
using my_books_dotnet_ef.Data.Services;

namespace my_books_dotnet_ef.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly BooksService _booksService;

        public BooksController(BooksService booksService)
        {
            this._booksService = booksService;
        }
        [HttpPost("add-book-with-authors")]
        public IActionResult AddBook([FromBody]BookVM book)
        {
            _booksService.AddBookWithAuthors(book);
            return Ok();
        }
        [HttpGet("get-books")]
        public List<Book> GetBooks()
        {
            var list = _booksService.GetBooks();
            return list;
        }
        [HttpGet("get-book-id")]
        public BookWithAuthorsVM GetBookById(int id)
        {
            return _booksService.GetBookById(id);
        }
        [HttpPut("update-book-by-id/{id}")]
        public Book UpdateBook(int id,[FromBody] BookVM bookToUpdate)
        {
    

            return _booksService.UpdateBookService(id,bookToUpdate);
        }
        [HttpDelete("delete-book-by-id/{id}")]
        public IActionResult DeleteBook(int id)
        {
            _booksService.DeleteBookService(id);
            return Ok();
        }
    }
}
