namespace BookLibrary.Model.Issuances.Service
{
    using Microsoft.EntityFrameworkCore;
    using Library.Model.Issuances;

    public class IssuanceService : IBookIssuanceService
    {
        private readonly LibraryDbContext _context;

        public IssuanceService(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<List<Issuance>> GetAllAsync()
        {
            return await _context.Issuances
                .Include(i => i.Copy)
                .ThenInclude(c => c.Book)
                .Include(i => i.Reader)
                .ToListAsync();
        }

        public async Task<Issuance?> GetByIdAsync(int id)
        {
            return await _context.Issuances
                .Include(i => i.Copy)
                .Include(i => i.Reader)
                .FirstOrDefaultAsync(i => i.IssuanceID == id);
        }

        public async Task IssueBookAsync(int copyId, int readerId)
        {
            var bookCopy = await _context.BookCopies
                .FirstOrDefaultAsync(c => c.CopyID == copyId);

            if (bookCopy == null)
                throw new InvalidOperationException("Book copy not found.");

            var alreadyIssued = await _context.Issuances
                .AnyAsync(i => i.CopyID == copyId && i.ReturnDate == null);

            if (alreadyIssued || bookCopy.StatusID == 2)
                throw new InvalidOperationException("This book copy is already issued.");

            var issuance = new Issuance
            {
                CopyID = copyId,
                ReaderID = readerId,
                IssuanceDate = DateTime.UtcNow,
                ReturnDate = null
            };

            bookCopy.StatusID = 2;

            _context.Issuances.Add(issuance);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var hasActiveIssuance = await _context.Issuances
                .AnyAsync(i =>
                    i.IssuanceID == id &&
                    i.ReturnDate == null);

            if (hasActiveIssuance)
                throw new InvalidOperationException("Cannot delete active issuance.");

            var issuance = await _context.Issuances
                .FirstOrDefaultAsync(i => i.IssuanceID == id);

            if (issuance == null)
                return;

            _context.Issuances.Remove(issuance);
            await _context.SaveChangesAsync();
        }

        public async Task ReturnBookAsync(int issuanceId)
        {
            var issuance = await _context.Issuances
                .FirstOrDefaultAsync(i => i.IssuanceID == issuanceId);

            if (issuance == null)
                throw new InvalidOperationException("Issuance not found.");

            if (issuance.ReturnDate != null)
                throw new InvalidOperationException("This book is already returned.");

            var bookCopy = await _context.BookCopies
                .FirstOrDefaultAsync(c => c.CopyID == issuance.CopyID);

            if (bookCopy != null)
            {
                bookCopy.StatusID = 1;
            }

            issuance.ReturnDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }
    }
}

