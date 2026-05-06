using OnTrack_Budgeting.Models.BudgetModel.IncomeModel;
using SQLite;

namespace OnTrack_Budgeting.Models.BudgetModel.ExpensesModel
{
    public class CategoryBudget: BaseEntity
    {
        // Set the period for which the budgeted amount applies
        public string BudgetPeriodId { get; set; } = string.Empty;
        [Ignore] public BudgetingPeriod? BudgetPeriod { get; set; }

        // Link the budgeted amount to a specific category (optional, can be null if not linked to a category)
        public string CategoryId { get; set; } = string.Empty;
        [Ignore] public Category? Category { get; set; }

        public decimal BudgetAmount { get; set; } = 0;

        [Ignore] public ICollection<Expense> Expenses { get; set; } = [];
}


}
