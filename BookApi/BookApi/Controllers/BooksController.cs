using BookApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace BookApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private Book[] _books = new Book[]
        {
            new Book{ Id = 1, Title = "Book One", Author = "Author One"},
            new Book{ Id = 2, Title = "Book Two", Author = "Author Two"},
            new Book{ Id = 3, Title = "Book Three", Author = "Author Three"}
        };

        [HttpGet]
        public ActionResult<IEnumerable<Book>> GetBooks()
        {
            return Ok(_books);
        }
    }
}
