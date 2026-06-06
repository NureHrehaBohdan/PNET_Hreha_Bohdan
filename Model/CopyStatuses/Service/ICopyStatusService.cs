using Library.Model.CopyStatuses;

namespace BookLibrary.Model.CopyStatuses.Service
{
    public interface ICopyStatusService
    {
        Task<List<CopyStatus>> GetAllAsync();
        Task<CopyStatus?> GetByIdAsync(int id);

        Task SetStatusAsync(int copyId, int statusId);
        Task DeleteAsync(int id);
    }
}
