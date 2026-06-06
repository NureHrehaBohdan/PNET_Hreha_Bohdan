namespace BookLibrary.Model.BookCopies.Service
{
    using Microsoft.EntityFrameworkCore;
    using Library.Model.BookCopies;
    using Library.Model.Issuances;

    public class BookCopyService : IBookCopyService
    {
        private readonly LibraryDbContext _context;

        public BookCopyService(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<List<BookCopy>> GetAllAsync()
        {
            return await _context.BookCopies
                .Include(c => c.Book)
                .Include(c => c.Status)
                .ToListAsync();
        }

        public async Task<List<BookCopy>> GetByBookIdAsync(int bookId)
        {
            return await _context.BookCopies
                .Where(c => c.BookID == bookId)
                .Include(c => c.Book)
                .Include(c => c.Status)
                .ToListAsync();
        }

        public async Task<BookCopy?> GetByIdAsync(int id)
        {
            return await _context.BookCopies
                .Include(c => c.Book)
                .Include(c => c.Status)
                .FirstOrDefaultAsync(c => c.CopyID == id);
        }

        public async Task CreateAsync(BookCopy copy)
        {
            _context.BookCopies.Add(copy);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(BookCopy copy)
        {
            _context.BookCopies.Update(copy);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            bool hasActiveIssuance = await _context.Issuances
                .AnyAsync(i => i.CopyID == id && i.ReturnDate == null);

            if (hasActiveIssuance)
            {
                throw new InvalidOperationException(
                    "Cant delete a book with active issuance");
            }

            var copy = await _context.BookCopies
                .FirstOrDefaultAsync(c => c.CopyID == id);

            if (copy == null)
                return;

            _context.BookCopies.Remove(copy);
            await _context.SaveChangesAsync();
        }
    }
}
