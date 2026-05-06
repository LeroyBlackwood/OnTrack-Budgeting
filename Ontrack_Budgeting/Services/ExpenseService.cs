using OnTrack_Budgeting.IServices;
using OnTrack_Budgeting.Models.BudgetModel.ExpensesModel;
using OnTrack_Budgeting.SqliteSerivce;

namespace OnTrack_Budgeting.Services
{
    public class ExpenseService : IService<Expense>, IExpenseService
    {
        private readonly ISqliteCon _db;

        public ExpenseService(ISqliteCon db) => _db = db;
        

        public Task<int> AddItemAsync(Expense item)
            => _db.InsertAsync(item);

        public Task<int> DeleteItemAsync(Expense item)
            => _db.Database.DeleteAsync(item);

        public Task<List<Expense>> GetExpenseByBudgetedAmtId(string budgetedAmtId)
            => _db.GetListAsync<Expense>("BudgetedAmountId", budgetedAmtId);


        public Task<Expense> GetItemByIdAsync(string itemId)
            => _db.Database.GetAsync<Expense>(itemId);

        public Task<List<Expense>> GetItemsForUserAsync(string userId)
        {
            throw new NotImplementedException();
        }

        public Task<int> UpdateItemAsync(Expense item)
            => _db.Database.UpdateAsync(item);
    }
}
