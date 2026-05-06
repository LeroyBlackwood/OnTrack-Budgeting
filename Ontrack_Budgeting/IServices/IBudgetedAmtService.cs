using OnTrack_Budgeting.Models.BudgetModel.ExpensesModel;

namespace OnTrack_Budgeting.IServices
{
    public interface IBudgetedAmtService
    {
        Task<List<CategoryBudget>> GetBudgetedAmtByCategoryId(string categoryId);

        Task<List<CategoryBudget>> GetBudgetedAmtByBudgetingPeriodId(string budgetPeriodId);
    }
}
