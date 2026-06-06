namespace BookLibrary.Model.Readers.Service
{
    using Microsoft.EntityFrameworkCore;
    using Library.Model.Readers;
    using Library.Model.Issuances;

    public class ReaderService : IReaderService
    {
        private readonly LibraryDbContext _context;

        public ReaderService(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<List<Reader>> GetAllAsync()
        {
            return await _context.Readers
                .Include(r => r.Issuances)
                    .ThenInclude(i => i.Copy)
                        .ThenInclude(c => c.Book)
                .ToListAsync();
        }

        public async Task<Reader?> GetByIdAsync(int id)
        {
            return await _context.Readers
                .Include(r => r.Issuances)
                .ThenInclude(i => i.Copy)
                .FirstOrDefaultAsync(r => r.ReaderID == id);
        }

        public async Task CreateAsync(Reader reader)
        {
            _context.Readers.Add(reader);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Reader reader)
        {
            var existing = await _context.Readers
                .FirstOrDefaultAsync(r => r.ReaderID == reader.ReaderID);

            if (existing == null)
                throw new InvalidOperationException("Reader not found.");

            existing.FirstName = reader.FirstName;
            existing.LastName = reader.LastName;
            existing.Email = reader.Email;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var hasActiveIssuance = await _context.Issuances
                .AnyAsync(i =>
                    i.ReaderID == id &&
                    i.ReturnDate == null);

            if (hasActiveIssuance)
                throw new InvalidOperationException(
                    "Cannot delete reader: there are active issued books.");

            var reader = await _context.Readers
                .Include(r => r.Issuances)
                .FirstOrDefaultAsync(r => r.ReaderID == id);

            if (reader == null)
                return;


            _context.Readers.Remove(reader);

            await _context.SaveChangesAsync();
        }

        public async Task DeleteIssuanceAsync(int issuanceId)
        {
            var issuance = await _context.Issuances
                .FirstOrDefaultAsync(i => i.IssuanceID == issuanceId);

            if (issuance == null)
                throw new InvalidOperationException("Issuance not found.");

            if (issuance.ReturnDate == null)
                throw new InvalidOperationException("Cannot delete an active issuance. The book must be returned first.");

            _context.Issuances.Remove(issuance);
            await _context.SaveChangesAsync();
        }
    }
}
