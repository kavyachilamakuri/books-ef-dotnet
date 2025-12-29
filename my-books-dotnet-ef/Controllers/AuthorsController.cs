using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using my_books_dotnet_ef.Data;
using my_books_dotnet_ef.Data.Models;
using my_books_dotnet_ef.Data.Services;

namespace my_books_dotnet_ef.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorsController : ControllerBase
    {
        private readonly AuthorsService _authorsService;

        public AuthorsController(AuthorsService authorsService)
        {
            this._authorsService = authorsService;
        }
        [HttpGet("get-authors")]
        public List<Author> GetBooks()
        {
            var list = _authorsService.GetAuthors();
            return list;
        }
        [HttpGet("get-author-id/{id}")]
        public Author GetBookById(int id)
        {
            return _authorsService.GetAuthorById(id);
        }
        [HttpPost("add-author")]
        public IActionResult AddAuthor([FromBody]AuthorVM authorVM)
        {
            _authorsService.AddAuthor(authorVM);
            return Ok();
        }
        [HttpGet("get-author-with-books/{id}")]
        public AuthorWithBooksVM GetAuthorWithBooks(int id)
        {
            var list = _authorsService.GetAuthorWithBooks(id);
            return list;

        }

    }
}
