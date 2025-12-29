using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using my_books_dotnet_ef.Data;
using my_books_dotnet_ef.Data.Models;
using my_books_dotnet_ef.Data.Services;

namespace my_books_dotnet_ef.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PublisherController : ControllerBase
    {
        private readonly PublisherService _publisherService;

        public PublisherController(PublisherService publisherService)
        {
            this._publisherService = publisherService;
        }
        [HttpPost("add-publisher")]
        public IActionResult AddPublisher([FromBody]PublisherVM publisherVM)
        {
           var ne= _publisherService.AddPublisher(publisherVM);
            return Created(nameof(AddPublisher),ne);
        }
        [HttpGet("get-publisher-with-books-and-authors/{id}")]
        public PublisherWithBooksAndAuthorsVM PublisherWithBooksAndAuthorsVM(int id)
        {
            var list= _publisherService.GetPublisherWithBooksAndAuthorsVM(id);
            return list;
        }
        [HttpGet("get-publisher-by-id")]
        public IActionResult GetPublisherById(int id)
        {
            var pub=_publisherService.GetPublisherById(id);
            if (pub != null)
                return Ok(pub);
            else return NotFound();
        }
        [HttpDelete("delete-publisher-by-id/{id}")]
        public IActionResult DeletePublisher(int id)
        {
            _publisherService.DeletePublisherById(id);
            return Ok();
        }
    }
}
