using OnTrack_Budgeting.IServices;
using OnTrack_Budgeting.Models.BudgetModel.IncomeModel;
using OnTrack_Budgeting.SqliteSerivce;

namespace OnTrack_Budgeting.Services
{
    public class IncomeService : IService<Income>, IIncomeService
    {
        private readonly ISqliteCon _db;
        public IncomeService(ISqliteCon db)
        {
            _db = db;
        }
        public Task<List<Income>> GetItemsForUserAsync(string userId)
            => _db.GetListAsync<Income>("UserId", userId);
        public Task<int> AddItemAsync(Income income)
            => _db.InsertAsync(income);
        public Task<Income> GetItemByIdAsync(string incomeId)
            => _db.Database.GetAsync<Income>(incomeId);
        public Task<int> UpdateItemAsync(Income income)
            => _db.Database.UpdateAsync(income);
        public Task<int> DeleteItemAsync(Income income)
            => _db.Database.DeleteAsync(income);


        public Task<List<Income>> GetIncomeByIncomeSourceId(string incSrcId)
            => _db.GetListAsync<Income>("IncomeSourceId", incSrcId);
    }
}
