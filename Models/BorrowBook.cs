using System.ComponentModel.DataAnnotations;

namespace LibraryAPI.Models
{
    // This class matches the columns of the BorrowBooks table.
    public class BorrowBook
    {
        // [Key] is required here because EF Core's naming convention only
        // auto-detects "Id" or "BorrowBookId" as the primary key. Since our
        // property is "BorrowId" (not "BorrowBookId"), we must tell EF Core
        // explicitly which property is the primary key.
        [Key]
        public int BorrowId { get; set; }
        public int BookId { get; set; }
        public int MemberId { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        // Navigation properties - these let LINQ join tables easily
        // using .Include(b => b.Book) and .Include(b => b.Member)
        public Book? Book { get; set; }
        public Member? Member { get; set; }
    }
}
