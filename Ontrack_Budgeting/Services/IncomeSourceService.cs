using OnTrack_Budgeting.IServices;
using OnTrack_Budgeting.Models.BudgetModel.ExpensesModel;
using OnTrack_Budgeting.Models.BudgetModel.IncomeModel;
using OnTrack_Budgeting.SqliteSerivce;

namespace OnTrack_Budgeting.Services
{
    // IncomeSourceService implements both the generic IService for IncomeSource_ and the specific IIncomeSourceService for additional queries
    public class IncomeSourceService : IService<IncomeSource_>
    {
        private readonly ISqliteCon _db;
        public IncomeSourceService(ISqliteCon db)
        {
            _db = db;
        }
        public Task<List<IncomeSource_>> GetItemsForUserAsync(string userId)
            => _db.GetListAsync<IncomeSource_>("UserId", userId);
        public Task<int> AddItemAsync(IncomeSource_ incomeSource)
            => _db.InsertAsync(incomeSource);
        public Task<IncomeSource_> GetItemByIdAsync(string incomeSourceId)
            => _db.Database.GetAsync<IncomeSource_>(incomeSourceId);
        public Task<int> UpdateItemAsync(IncomeSource_ incomeSource)
            => _db.Database.UpdateAsync(incomeSource);
        public Task<int> DeleteItemAsync(IncomeSource_ incomeSource)
            => _db.Database.DeleteAsync(incomeSource);
    }
}
