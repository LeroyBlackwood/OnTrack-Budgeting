using OnTrack_Budgeting.Models.BudgetModel.ExpensesModel;
using OnTrack_Budgeting.Models.BudgetModel.IncomeModel;

namespace OnTrack_Budgeting.IServices
{
    public interface IIncomeService 
    {
        Task<List<Income>> GetIncomeByIncomeSourceId(string incSrcId);
    }
}
