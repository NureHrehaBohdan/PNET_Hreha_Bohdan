using Library.Model.BookCopies;

namespace Library.Model.Books
{
    public class Book
    {
        public int BookID { get; set; }

        public string Title { get; set; }

        public string AuthorName { get; set; }

        public string PublisherName { get; set; }

        public ICollection<BookCopy> BookCopies { get; set; }
    }
}