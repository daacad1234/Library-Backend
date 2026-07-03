using Microsoft.AspNetCore.Mvc;
using LibraryAPI.Data;
using LibraryAPI.Models;

namespace LibraryAPI.Controllers
{
    [ApiController]
    [Route("api/books")]
    public class BooksController : ControllerBase
    {
        private readonly LibraryDbContext _context;

        public BooksController(LibraryDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAllBooks()
        {
            try
            {
                var books = _context.Books.ToList();
                return Ok(books);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetBookById(int id)
        {
            try
            {
                var book = _context.Books.FirstOrDefault(b => b.BookId == id);

                if (book == null)
                    return NotFound($"No book found with ID {id}");

                return Ok(book);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("search")]
        public IActionResult SearchBooks([FromQuery] string title)
        {
            try
            {
                var results = _context.Books
                    .Where(b => b.Title.Contains(title))
                    .ToList();

                return Ok(results);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        public IActionResult AddBook([FromBody] Book newBook)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(newBook.Title) ||
                    string.IsNullOrWhiteSpace(newBook.Author))
                {
                    return BadRequest("Title and Author are required.");
                }

                _context.Books.Add(newBook);
                _context.SaveChanges();

                return Ok("Book added successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut("{id}")]
        public IActionResult UpdateBook(int id, [FromBody] Book updatedBook)
        {
            try
            {
                var book = _context.Books.Find(id);

                if (book == null)
                    return NotFound($"No book found with ID {id}");

                if (string.IsNullOrWhiteSpace(updatedBook.Title) ||
                    string.IsNullOrWhiteSpace(updatedBook.Author))
                {
                    return BadRequest("Title and Author are required.");
                }

                book.Title = updatedBook.Title;
                book.Author = updatedBook.Author;
                book.Quantity = updatedBook.Quantity;

                _context.SaveChanges();

                return Ok("Book updated successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteBook(int id)
        {
            try
            {
                var book = _context.Books.Find(id);

                if (book == null)
                    return NotFound($"No book found with ID {id}");

                _context.Books.Remove(book);
                _context.SaveChanges();

                return Ok("Book deleted successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}