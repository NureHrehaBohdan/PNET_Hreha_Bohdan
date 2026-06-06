using Library.Model.Issuances;

namespace BookLibrary.Model.Issuances.Service
{
    public interface IBookIssuanceService
    {
        Task<List<Issuance>> GetAllAsync();
        Task<Issuance?> GetByIdAsync(int id);

        Task IssueBookAsync(int copyId, int readerId);
        Task ReturnBookAsync(int issuanceId);

        Task DeleteAsync(int id);
    }
}
