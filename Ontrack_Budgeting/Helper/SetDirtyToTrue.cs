using OnTrack_Budgeting.IServices;
using OnTrack_Budgeting.Models;
using OnTrack_Budgeting.Models.AddressModel;
using OnTrack_Budgeting.Models.BudgetModel.ExpensesModel;
using OnTrack_Budgeting.Models.BudgetModel.IncomeModel;
using OnTrack_Budgeting.Services;
using OnTrack_Budgeting.SessionHandler;
using OnTrack_Budgeting.SqliteSerivce;
using System;
using System.Collections.Generic;
using System.Text;

namespace OnTrack_Budgeting.Helper
{
    public class SetDirtyToTrue
    {
        private readonly IService<BudgetingPeriod> _budgetingPeriodService;

        // Category, CategoryBudget, Expense
        private readonly IService<Category> _category;
        private readonly IService<CategoryBudget> _categoryBudget;
        private readonly IBudgetedAmtService _budgetedAmtService;

        private readonly IService<Expense> _expense;
        private readonly IExpenseService _expenseService;

        // IncomeSource, Income
        private readonly IService<IncomeSource_> _incomeSource;
        private readonly IService<Income> _incomeService2;
        private readonly IIncomeService _incomeService;

        // Login, User, Address, State, Country
        private readonly ISqliteCon _sqliteCon;

        // SessionUser to get the current user ID
        private readonly SessionUser _su;

        public SetDirtyToTrue(
            
            IService<BudgetingPeriod> budgetingPeriodService,

            IService<Category> category,
            IService<CategoryBudget> categoryBudget,
            IService<Expense> expense,
            
            IBudgetedAmtService budgetedAmtService,
            IExpenseService expenseService,

            IService<IncomeSource_> incomeSource,
            IService<Income> incomeService2,
            IIncomeService incomeService,

            SessionUser su,
            ISqliteCon sqliteCon
            )
        {
            _budgetingPeriodService = budgetingPeriodService;
            _category = category;
            _categoryBudget = categoryBudget;
            _expense = expense;

            _budgetedAmtService = budgetedAmtService;
            _expenseService = expenseService;

            _incomeService = incomeService;
            _incomeService2 = incomeService2;
            _incomeSource = incomeSource;
            _su = su;

            _sqliteCon = sqliteCon;
        }
        public async Task SetAllTableDirtyToTrue()
        {
            var incomeSources = await _incomeSource.GetItemsForUserAsync(_su.Id);

            var categories = await _category.GetItemsForUserAsync(_su.Id);

            var budgetingPeriods = await _budgetingPeriodService.GetItemsForUserAsync(_su.Id);

            var logins = await _sqliteCon.Database.Table<Login>().ToListAsync();

            var users = await _sqliteCon.Database.Table<User>().ToListAsync();
            var addresses = await _sqliteCon.Database.Table<Address>().ToListAsync();
            var states = await _sqliteCon.Database.Table<State>().ToListAsync();
            var countries = await _sqliteCon.Database.Table<Country>().ToListAsync();


            // Set IsDirty to true for all items in each table,
            // and update UpdatedAtUtc to current UTC time for each item.
            if (incomeSources != null && incomeSources.Count > 0)
                foreach (var item in incomeSources)
                {
                    item.IsDirty = true;
                    item.UpdatedAtUtc = DateTime.UtcNow;

                    await _incomeSource.UpdateItemAsync(item);

                    var incomes = await _incomeService.GetIncomeByIncomeSourceId(item.Id);

                    if (incomes != null && incomes.Count > 0)
                        foreach (var income in incomes)
                        {
                            income.IsDirty = true;
                            income.UpdatedAtUtc = DateTime.UtcNow;

                            await _incomeService2.UpdateItemAsync(income);
                        }
                }


            // Set IsDirty to true for all items in each table,
            // and update UpdatedAtUtc to current UTC time for each item.
            if (categories != null && categories.Count > 0)
                foreach (var item in categories)
                {
                    item.IsDirty = true;
                    item.UpdatedAtUtc = DateTime.UtcNow;

                    await _category.UpdateItemAsync(item);

                    var categoryBudgets = await _budgetedAmtService.GetBudgetedAmtByCategoryId(item.Id);

                    if (categoryBudgets != null && categoryBudgets.Count > 0)
                        foreach (var budget in categoryBudgets)
                        {
                            budget.IsDirty = true;
                            budget.UpdatedAtUtc = DateTime.UtcNow;

                            await _categoryBudget.UpdateItemAsync(budget);


                            var expenses = await _expenseService.GetExpenseByBudgetedAmtId(budget.Id);

                            if (expenses != null && expenses.Count > 0)
                                foreach (var expense in expenses)
                                {
                                    expense.IsDirty = true;
                                    expense.UpdatedAtUtc = DateTime.UtcNow;

                                    await _expense.UpdateItemAsync(expense);
                                }


                        }

                }

            if(budgetingPeriods != null && budgetingPeriods.Count > 0)
                foreach (var item in budgetingPeriods)
                {   // Only set IsDirty to true for the current user's logins,
                    // as other users' data should not be modified.
                    if (_su.Id != item.UserId)
                        continue;
                    item.IsDirty = true;
                    item.UpdatedAtUtc = DateTime.UtcNow;

                    await _budgetingPeriodService.UpdateItemAsync(item);
                }

            if(logins != null && logins.Count > 0)
                foreach (var item in logins)
                {
                    // Only set IsDirty to true for the current user's logins,
                    // as other users' data should not be modified.
                    if (_su.Id != item.UserId)
                        continue;
                    item.IsDirty = true;
                    item.UpdatedAtUtc = DateTime.UtcNow;

                    await _sqliteCon.Database.UpdateAsync(item);
                }

            if(users != null && users.Count > 0)
                foreach (var item in users)
                {
                    // Only set IsDirty to true for the current user,
                    // as other users' data should not be modified.
                    if (_su.Id != item.Id)
                        continue;
                    item.IsDirty = true;
                    item.UpdatedAtUtc = DateTime.UtcNow;

                    await _sqliteCon.Database.UpdateAsync(item);
                }

            if(addresses != null && addresses.Count > 0)
                foreach (var item in addresses)
                {
                    item.IsDirty = true;
                    item.UpdatedAtUtc = DateTime.UtcNow;

                    await _sqliteCon.Database.UpdateAsync(item);
                }

            if(states != null && states.Count > 0)
                foreach (var item in states)
                {
                    item.IsDirty = true;
                    item.UpdatedAtUtc = DateTime.UtcNow;

                    await _sqliteCon.Database.UpdateAsync(item);
                }

            if(countries != null && countries.Count > 0)
                foreach (var item in countries)
                {
                    item.IsDirty = true;
                    item.UpdatedAtUtc = DateTime.UtcNow;

                    await _sqliteCon.Database.UpdateAsync(item);
                }
        }
    }
}
