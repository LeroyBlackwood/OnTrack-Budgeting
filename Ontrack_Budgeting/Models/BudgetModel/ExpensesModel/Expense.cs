using SQLite;

namespace OnTrack_Budgeting.Models.BudgetModel.ExpensesModel
{
    // Expense.cs
    public class Expense : BaseEntity
    {
        //Set the budgeted amount for the expense (optional, can be null if not linked to a budgeted amount)
        public string? BudgetedAmountId { get; set; } = null;

        //The day the expense occurred
        public DateTime ExpenseDate { get; set; }
        public string ExpenseNote { get; set; } = "";
        public decimal Amount { get; set; }

    }
}
