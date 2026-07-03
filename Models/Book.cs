namespace LibraryAPI.Models
{
    // This class matches the columns of the Books table.
    public class Book
    {
        public int BookId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }
}
