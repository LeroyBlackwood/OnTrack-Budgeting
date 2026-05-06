using OnTrack_Budgeting.Models.BudgetModel.ExpensesModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace OnTrack_Budgeting.IServices
{
    public interface IExpenseService
    {
        Task<List<Expense>> GetExpenseByBudgetedAmtId(string budgetedAmtId);
    }
}
