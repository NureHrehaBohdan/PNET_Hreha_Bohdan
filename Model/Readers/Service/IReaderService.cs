using Library.Model.Readers;

namespace BookLibrary.Model.Readers.Service
{
    public interface IReaderService
    {
        Task<List<Reader>> GetAllAsync();
        Task<Reader?> GetByIdAsync(int id);

        Task CreateAsync(Reader reader);
        Task UpdateAsync(Reader reader);
        Task DeleteAsync(int id);

        Task DeleteIssuanceAsync(int issuanceId);
    }
}
