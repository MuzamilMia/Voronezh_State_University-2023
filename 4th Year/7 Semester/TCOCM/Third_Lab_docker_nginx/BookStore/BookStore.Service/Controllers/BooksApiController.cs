using BookStore.BL.Books;
using BookStore.BL.Books.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BookStore.Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksApiController : ControllerBase
    {
        private readonly IBooksManager _booksManager;

        public BooksApiController(IBooksManager booksManager)
        {
            _booksManager = booksManager;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookBL>>> GetBooks()
        {
            var books = await _booksManager.GetAllAsync();
            return Ok(books);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BookBL>> GetBook(int id)
        {
            var book = await _booksManager.GetByIdAsync(id);
            if (book == null) return NotFound();
            return Ok(book);
        }

        // POST: api/BooksApi
        [HttpPost]
        public async Task<ActionResult<int>> CreateBook(BookBL book)
        {
            // Default values to satisfy foreign key constraints
            book.TypeId = 1;
            book.UserId = 1;

            var newId = await _booksManager.CreateAsync(book);
            return Ok(newId);
        }

        // DELETE: api/BooksApi/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var existing = await _booksManager.GetByIdAsync(id);
            if (existing == null) return NotFound();

            await _booksManager.DeleteAsync(id);
            return NoContent();
        }
    }
}