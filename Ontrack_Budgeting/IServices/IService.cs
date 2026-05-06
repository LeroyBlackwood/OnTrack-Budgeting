using OnTrack_Budgeting.Models.BudgetModel;

namespace OnTrack_Budgeting.IServices
{

    // Generic service interface for CRUD operations
    public interface IService<T> where T : class
    {
        Task<List<T>> GetItemsForUserAsync(string userId);
        Task<int> AddItemAsync(T item);
        Task<T> GetItemByIdAsync(string itemId);
        Task<int> UpdateItemAsync(T item);
        Task<int> DeleteItemAsync(T item);
    }
}
