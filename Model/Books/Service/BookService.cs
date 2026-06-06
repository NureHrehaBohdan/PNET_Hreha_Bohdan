using BookLibrary.Model.BookCopies.Service;
using Library.Model.Books;
using Microsoft.EntityFrameworkCore;

namespace BookLibrary.Model.Books.Service
{
    public class BookService : IBookService
    {
        private readonly LibraryDbContext _context;
        private readonly IBookCopyService _bookCopyService;

        public BookService(LibraryDbContext context, IBookCopyService bookCopyService)
        {
            _context = context;
            _bookCopyService = bookCopyService;
        }

        public async Task<List<Book>> GetAllAsync()
        {
            return await _context.Books
                .Include(b => b.BookCopies)
                    .ThenInclude(c => c.Status)
                .ToListAsync();
        }

        public async Task<Book?> GetByIdAsync(int id)
        {
            return await _context.Books.FindAsync(id);
        }

        public async Task CreateAsync(Book book)
        {
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Book book)
        {
            _context.Books.Update(book);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var hasActive = await HasActiveIssuancesForBookAsync(id);

            if (hasActive)
                throw new InvalidOperationException(
                    "Cannot delete book: there are active issued copies.");

            var book = await _context.Books
                .Include(b => b.BookCopies)
                .FirstOrDefaultAsync(b => b.BookID == id);

            if (book == null)
                return;

            _context.Books.Remove(book);

            await _context.SaveChangesAsync();
        }

        private async Task<bool> HasActiveIssuancesForBookAsync(int bookId)
        {
            return await _context.Issuances
                .AnyAsync(i =>
                    i.Copy.BookID == bookId &&
                    i.ReturnDate == null);
        }
    }
}
