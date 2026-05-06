using OnTrack_Budgeting.IServices;
using OnTrack_Budgeting.Models.BudgetModel.ExpensesModel;
using OnTrack_Budgeting.SqliteSerivce;

namespace OnTrack_Budgeting.Services
{
    public class BudgetedAmtService : IService<CategoryBudget>, IBudgetedAmtService
    {
        private readonly ISqliteCon _db;
        public BudgetedAmtService(ISqliteCon db)
        {
            _db = db; 
        }
        public Task<int> AddItemAsync(CategoryBudget item)
            => _db.InsertAsync(item);

        public Task<int> DeleteItemAsync(CategoryBudget item)
            => _db.Database.DeleteAsync(item);

        public Task<List<CategoryBudget>> GetBudgetedAmtByCategoryId(string categoryId)
            => _db.GetListAsync<CategoryBudget>("CategoryId", categoryId);

        public Task<CategoryBudget> GetItemByIdAsync(string itemId)
            => _db.Database.GetAsync<CategoryBudget>(itemId);

        public Task<List<CategoryBudget>> GetItemsForUserAsync(string userId)
            => throw new NotImplementedException();
        
        public Task<List<CategoryBudget>> GetBudgetedAmtByBudgetingPeriodId(string budgetPeriodId)
            => _db.GetListAsync<CategoryBudget>("BudgetPeriodId", budgetPeriodId);


        public Task<int> UpdateItemAsync(CategoryBudget item)
            => _db.Database.UpdateAsync(item);
    }
}
