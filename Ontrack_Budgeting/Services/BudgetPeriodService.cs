using OnTrack_Budgeting.IServices;
using OnTrack_Budgeting.Models.BudgetModel.IncomeModel;
using OnTrack_Budgeting.SqliteSerivce;

namespace OnTrack_Budgeting.Services
{
    public class BudgetPeriodService : IService<BudgetingPeriod>
    {
        private readonly ISqliteCon _db;
        public BudgetPeriodService(ISqliteCon db)
        {
            _db = db;
        }
        public Task<List<BudgetingPeriod>> GetItemsForUserAsync(string userId)
            => _db.GetListAsync<BudgetingPeriod>("UserId", userId);
        public Task<int> AddItemAsync(BudgetingPeriod budgetingPeriod)
            => _db.InsertAsync(budgetingPeriod);
        public Task<BudgetingPeriod> GetItemByIdAsync(string budgetingPeriodId)
            => _db.Database.GetAsync<BudgetingPeriod>(budgetingPeriodId);
        public Task<int> UpdateItemAsync(BudgetingPeriod budgetingPeriod)
            => _db.Database.UpdateAsync(budgetingPeriod);
        public Task<int> DeleteItemAsync(BudgetingPeriod budgetingPeriod)
            => _db.Database.DeleteAsync(budgetingPeriod);
    }
}
