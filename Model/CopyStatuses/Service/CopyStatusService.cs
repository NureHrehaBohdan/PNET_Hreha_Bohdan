namespace BookLibrary.Model.CopyStatuses.Service
{
    using Microsoft.EntityFrameworkCore;
    using Library.Model.CopyStatuses;
    using Library.Model.BookCopies;

    public class CopyStatusService : ICopyStatusService
    {
        private readonly LibraryDbContext _context;

        public CopyStatusService(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<List<CopyStatus>> GetAllAsync()
        {
            return await _context.CopyStatuses
                .ToListAsync();
        }

        public async Task<CopyStatus?> GetByIdAsync(int id)
        {
            return await _context.CopyStatuses
                .FirstOrDefaultAsync(s => s.StatusID == id);
        }

        public async Task SetStatusAsync(int copyId, int statusId)
        {
            var copy = await _context.BookCopies
                .FirstOrDefaultAsync(c => c.CopyID == copyId);

            if (copy == null)
                throw new InvalidOperationException("Book copy not found.");

            var statusExists = await _context.CopyStatuses
                .AnyAsync(s => s.StatusID == statusId);

            if (!statusExists)
                throw new InvalidOperationException("Status not found.");

            copy.StatusID = statusId;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var hasBooksWithStatus = await _context.BookCopies
                .AnyAsync(c => c.StatusID == id);

            if (hasBooksWithStatus)
                throw new InvalidOperationException(
                    "Cannot delete status: there are book copies using this status.");

            var status = await _context.CopyStatuses
                .FirstOrDefaultAsync(s => s.StatusID == id);

            if (status == null)
                return;

            _context.CopyStatuses.Remove(status);
            await _context.SaveChangesAsync();
        }
    }
}
