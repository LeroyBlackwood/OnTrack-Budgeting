using OnTrack_Budgeting.Models;

namespace OnTrack_Budgeting.FirebaseApi.Isync
{
    // This interface defines the contract for a repository that manages entities
    public interface ISyncableRepository<T> where T : BaseEntity, new()
    {
        Task<List<T>> GetDirtyAsync();
        Task<List<T>> GetAllAsync();
        Task<T?> GetByIdAsync(string id);
        Task InsertOrReplaceAsync(T entity);
        Task MarkSyncedAsync(string id, DateTime syncedAtUtc);
    }
}
    