using OnTrack_Budgeting.IServices;
using OnTrack_Budgeting.Models;
using OnTrack_Budgeting.Models.BudgetModel.ExpensesModel;
using OnTrack_Budgeting.SqliteSerivce;

namespace OnTrack_Budgeting.Services
{
    // Service class to handle category operations
    public class CategoryService : IService<Category>
    {
        private readonly ISqliteCon _db;
        public CategoryService(ISqliteCon db)
        {
            _db = db;
        }


        public Task<List<Category>> GetItemsForUserAsync(string userId)
            => _db.GetListAsync<Category>("UserId", userId);

        public Task<int> AddItemAsync(Category category)
            => _db.InsertAsync(category);

        public Task<Category?> GetItemByIdAsync(string categoryId)
            => _db.Database.GetAsync<Category?>(categoryId);

        public Task<int> UpdateItemAsync(Category category)
            => _db.Database.UpdateAsync(category);

        public Task<int> DeleteItemAsync(Category category)
            => _db.Database.DeleteAsync(category);

    }
}
