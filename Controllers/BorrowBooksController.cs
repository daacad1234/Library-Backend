using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryAPI.Data;
using LibraryAPI.Models;

namespace LibraryAPI.Controllers
{
    [ApiController]
    [Route("api/borrowbooks")]
    public class BorrowBooksController : ControllerBase
    {
        private readonly LibraryDbContext _context;

        public BorrowBooksController(LibraryDbContext context)
        {
            _context = context;
        }

        // GET: api/borrowbooks -> Report page data (joins Book and Member info)
        [HttpGet]
        public IActionResult GetAllBorrowRecords()
        {
            var records = _context.BorrowBooks
                .Include(b => b.Book)
                .Include(b => b.Member)
                .Select(b => new
                {
                    b.BorrowId,
                    BookTitle = b.Book!.Title,
                    MemberName = b.Member!.Name,
                    b.IssueDate,
                    b.ReturnDate,
                    Status = b.ReturnDate == null ? "Borrowed" : "Returned"
                })
                .ToList();

            return Ok(records);
        }

        // GET: api/borrowbooks/status/borrowed -> Filter report by status (LINQ: Where)
        [HttpGet("status/{status}")]
        public IActionResult GetByStatus(string status)
        {
            var query = _context.BorrowBooks
                .Include(b => b.Book)
                .Include(b => b.Member)
                .AsQueryable();

            if (status.ToLower() == "borrowed")
                query = query.Where(b => b.ReturnDate == null);
            else if (status.ToLower() == "returned")
                query = query.Where(b => b.ReturnDate != null);

            var result = query.Select(b => new
            {
                b.BorrowId,
                BookTitle = b.Book!.Title,
                MemberName = b.Member!.Name,
                b.IssueDate,
                b.ReturnDate,
                Status = b.ReturnDate == null ? "Borrowed" : "Returned"
            }).ToList();

            return Ok(result);
        }

        // POST: api/borrowbooks -> Issue a new borrow record
        [HttpPost]
        public IActionResult AddBorrowRecord([FromBody] BorrowBook newRecord)
        {
            // Check if book exists and has available quantity
            Book? book = _context.Books.Find(newRecord.BookId);
            if (book == null)
                return NotFound($"Book with ID {newRecord.BookId} not found.");
            
            if (book.Quantity <= 0)
                return BadRequest($"No copies of '{book.Title}' are available.");

            // Reduce book quantity
            book.Quantity--;

            newRecord.IssueDate = DateTime.Now;
            newRecord.ReturnDate = null;

            _context.BorrowBooks.Add(newRecord);
            _context.Books.Update(book);
            _context.SaveChanges();

            return Ok($"Book issued successfully. {book.Quantity} copies remaining.");
        }

        // PUT: api/borrowbooks/5/return -> Mark a record as returned
        [HttpPut("{id}/return")]
        public IActionResult ReturnBook(int id)
        {
            BorrowBook? record = _context.BorrowBooks.Find(id);

            if (record == null)
                return NotFound($"No record found with ID {id}");

            // Restore book quantity
            Book? book = _context.Books.Find(record.BookId);
            if (book != null)
            {
                book.Quantity++;
                _context.Books.Update(book);
            }

            record.ReturnDate = DateTime.Now;
            _context.SaveChanges();

            return Ok($"Book marked as returned. Quantity restored to {book?.Quantity ?? 0}.");
        }
    }
}
