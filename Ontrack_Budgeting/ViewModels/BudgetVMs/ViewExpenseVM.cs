using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OnTrack_Budgeting.Helper;
using OnTrack_Budgeting.Helper.SyncAllHelperService;
using OnTrack_Budgeting.IServices;
using OnTrack_Budgeting.Models.BudgetModel.ExpensesModel;
using OnTrack_Budgeting.Models.BudgetModel.IncomeModel;
using OnTrack_Budgeting.SessionHandler;
using OnTrack_Budgeting.Views;
using System.Collections.ObjectModel;

namespace OnTrack_Budgeting.ViewModels.BudgetVMs
{
    [QueryProperty(nameof(SelectedCategory), "GetCategory")]
    public partial class ViewExpenseVM : BaseVM
    {
        [ObservableProperty]
        private ObservableCollection<Expense> expenses = [];

        [ObservableProperty]
        private ObservableCollection<Category> categories = [];

        [ObservableProperty]
        private Expense? selectedExpense;

        [ObservableProperty]
        private PeriodBudgetInfoDto? selectedCategory;

        [ObservableProperty]
        private BudgetingPeriod? selectedBudgetingPeriod;

        [ObservableProperty]
        private string period = string.Empty;
        
        [ObservableProperty]
        private string viewdetailsImage = string.Empty;

        [ObservableProperty]
        private string manageExpense = string.Empty;

        [ObservableProperty]
        private string mBudget = string.Empty;

        [ObservableProperty]
        private string getExpenseNote = string.Empty;

        [ObservableProperty]
        private decimal getExpenseAmount = 0;

        [ObservableProperty]
        private DateTime getExpenseDate = DateTime.Today;

        private readonly IExpenseService _expenseService;
        private readonly IBudgetedAmtService _budgetAmtService;
        private readonly IService<Expense> _expenseDb;
        private readonly IService<BudgetingPeriod> _budgetingPeriodDb;
        private readonly IService<CategoryBudget> _budgetAmtDb;
        private readonly IService<Category> _categoryDb;
        private readonly SessionUser _su;
        private readonly SyncAllService _syncAllService;

        public ViewExpenseVM(
            IService<BudgetingPeriod> budgetingPeriodDb,
            IExpenseService expenseService,
            IService<Expense> expenseDb,
            IBudgetedAmtService budgetAmtService,
            IService<CategoryBudget> budgetAmtDb,
            IService<Category> categoryDb,
            SessionUser su, SyncAllService syncAllService)
        {
            _budgetingPeriodDb = budgetingPeriodDb;
            _expenseService = expenseService;
            _expenseDb = expenseDb;
            _budgetAmtService = budgetAmtService;
            _budgetAmtDb = budgetAmtDb;
            _categoryDb = categoryDb;
            _syncAllService = syncAllService;
            _su = su;

            Title = "View Expenses";
            ViewdetailsImage = "viewdetails.jpg";
            MBudget = "managebudget.jpg";
            Editbtn = "editbtn.jpg";
            Delbtn = "delbtn.png";
            ManageExpense = "Create Expense";
            Cancel_ = "cancel.jpg";
        }

        // Load expenses for the selected category and period
        [RelayCommand]
        private async Task LoadExpense(PeriodBudgetInfoDto? category)
        {
            try
            {

                if (category == null)
                {
                    Expenses.Clear();
                    IsForm = false;
                    return;
                }

                if (string.IsNullOrWhiteSpace(category.BudgetId))
                {
                    await Shell.Current.DisplayAlertAsync("Error", "No budget was found for the selected category.", "OK");
                    Expenses.Clear();
                    IsForm = false;
                    return;
                }

                if (string.IsNullOrWhiteSpace(category.PeriodId))
                {
                    await Shell.Current.DisplayAlertAsync("Error", "No budgeting period was found for the selected category.", "OK");
                    Expenses.Clear();
                    IsForm = false;
                    return;
                }

                var period = await _budgetingPeriodDb.GetItemByIdAsync(category.PeriodId);

                if (period == null)
                {
                    await Shell.Current.DisplayAlertAsync("Error", "The selected budgeting period could not be found.", "OK");
                    Expenses.Clear();
                    IsForm = false;
                    return;
                }

                SelectedBudgetingPeriod = period;

                Period = $"{period.PeriodStart:yyyy-MMM-dd} - {period.PeriodEnd:yyyy-MMM-dd}";

                var expenseList = await _expenseService
                    .GetExpenseByBudgetedAmtId(category.BudgetId) ?? new List<Expense>();

                // Filter only valid expenses within the period
                var filteredExpenses = expenseList
                    .Where(e =>
                        !e.IsDeleted &&
                        e.ExpenseDate.Date >= period.PeriodStart.Date &&
                        e.ExpenseDate.Date <= period.PeriodEnd.Date)
                    .OrderByDescending(e => e.ExpenseDate)
                    .ToList();

                Expenses = new ObservableCollection<Expense>(filteredExpenses);

                // ❌ REMOVED: Sync should NOT run here
                // Reason: This is a READ operation, not write
                // await new HasInternet().TryPushAsync(...);

                IsForm = Expenses.Count == 0;
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync(
                    "Error",
                    $"An error occurred while loading expenses: {ex.Message}",
                    "OK");
            }
        }
        [RelayCommand]
        private async Task ManageBudget()
        {
            await Shell.Current.GoToAsync(nameof(ManageBudgetPage));
        }

        [RelayCommand]
        private async Task AddExpense()
        {
            try
            {
                if (SelectedCategory == null)
                {
                    await Shell.Current.DisplayAlertAsync(
                        "Error",
                        "No category was selected.",
                        "OK");
                    return;
                }

                if (string.IsNullOrWhiteSpace(SelectedCategory.BudgetId))
                {
                    await Shell.Current.DisplayAlertAsync(
                        "Error",
                        "No budget exists for the selected category.",
                        "OK");
                    return;
                }

                if (string.IsNullOrWhiteSpace(SelectedCategory.PeriodId))
                {
                    await Shell.Current.DisplayAlertAsync(
                        "Error",
                        "No budgeting period exists for the selected category.",
                        "OK");
                    return;
                }

                SelectedBudgetingPeriod = await _budgetingPeriodDb.GetItemByIdAsync(SelectedCategory.PeriodId);

                Period = $"{SelectedBudgetingPeriod.PeriodStart:yyyy-MMM-dd} - {SelectedBudgetingPeriod.PeriodEnd:yyyy-MMM-dd}";
                SelectedExpense = null;
                GetExpenseNote = string.Empty;
                GetExpenseAmount = 0;
                GetExpenseDate = DateTime.Today;

                IsCreating = true;
                ManageExpense = "Create Expense";
                IsForm = true;
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync(
                    "Error",
                    $"Unable to prepare the expense form: {ex.Message}",
                    "OK");
            }
        }

        [RelayCommand]
        private void EditExpense(Expense? expense)
        {
            if (expense == null)
                return;

            SelectedExpense = expense;

            Period = $"{SelectedBudgetingPeriod?.PeriodStart:yyyy-MMM-dd} - {SelectedBudgetingPeriod?.PeriodEnd:yyyy-MMM-dd}";
            GetExpenseNote = expense.ExpenseNote ?? string.Empty;
            GetExpenseAmount = expense.Amount;
            GetExpenseDate = expense.ExpenseDate;

            IsCreating = false;
            ManageExpense = "Edit Expense";
            IsForm = true;
        }

        // Soft delete approach: Mark as deleted instead of removing from DB
        [RelayCommand]
        private async Task DeleteExpense(Expense? expense)
        {
            if (expense == null || IsBusy)
                return;

            var confirm = await Shell.Current.DisplayAlertAsync(
                "Delete Expense",
                "Are you sure you want to delete the selected expense?",
                "Yes",
                "No");

            if (!confirm)
                return;

            try
            {
                IsBusy = true;

                // Soft delete
                expense.IsDeleted = true;
                expense.IsDirty = true;
                expense.UpdatedAtUtc = DateTime.UtcNow;

                await _expenseDb.UpdateItemAsync(expense);

                // ✅ Sync ONLY after successful DB update
                await new HasInternet().TryPushAsync(_su.firebaseId, _syncAllService);

                await Shell.Current.DisplayAlertAsync("Success", "Expense deleted successfully.", "OK");

                await LoadExpense(SelectedCategory);
                ResetForm(keepCategory: true);
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync(
                    "Error",
                    $"An error occurred while deleting the expense: {ex.Message}",
                    "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task ViewExpense()
        {
            IsForm = false;
            ResetForm(keepCategory: true);
            await LoadExpense(SelectedCategory);
        }

        // Save command handles both create and update logic based on whether SelectedExpense is null
        [RelayCommand]
        private async Task SaveExpense()
        {
            if (IsBusy) return;

            if (SelectedCategory == null || string.IsNullOrWhiteSpace(SelectedCategory.BudgetId))
            {
                await Shell.Current.DisplayAlertAsync("Missing Budget", "Please select a valid category budget.", "OK");
                return;
            }

            if (GetExpenseAmount <= 0)
            {
                await Shell.Current.DisplayAlertAsync("Invalid Amount", "Please enter an amount greater than zero.", "OK");
                return;
            }

            if (SelectedBudgetingPeriod != null)
            {
                if (GetExpenseDate.Date < SelectedBudgetingPeriod.PeriodStart.Date ||
                    GetExpenseDate.Date > SelectedBudgetingPeriod.PeriodEnd.Date)
                {
                    await Shell.Current.DisplayAlertAsync(
                        "Invalid Date",
                        $"Expense date must be between {SelectedBudgetingPeriod.PeriodStart:yyyy-MM-dd} and {SelectedBudgetingPeriod.PeriodEnd:yyyy-MM-dd}.",
                        "OK");
                    return;
                }
            }

            try
            {
                IsBusy = true;

                IsCreating = SelectedExpense == null;

                if (IsCreating)
                {
                    var newExpense = new Expense
                    {
                        BudgetedAmountId = SelectedCategory.BudgetId,
                        Amount = GetExpenseAmount,
                        ExpenseDate = GetExpenseDate,
                        ExpenseNote = GetExpenseNote ?? string.Empty,

                        // ✅ REQUIRED for sync
                        IsDeleted = false,
                        IsDirty = true,
                        UpdatedAtUtc = DateTime.UtcNow
                    };

                    await _expenseDb.AddItemAsync(newExpense);

                    await Shell.Current.DisplayAlertAsync("Success", "Expense added successfully.", "OK");
                }
                else
                {
                    if (SelectedExpense == null)
                    {
                        await Shell.Current.DisplayAlertAsync("Error", "No expense was selected for editing.", "OK");
                        return;
                    }

                    SelectedExpense.Amount = GetExpenseAmount;
                    SelectedExpense.ExpenseDate = GetExpenseDate;
                    SelectedExpense.ExpenseNote = GetExpenseNote ?? string.Empty;

                    // ✅ REQUIRED for sync
                    SelectedExpense.UpdatedAtUtc = DateTime.UtcNow;
                    SelectedExpense.IsDirty = true;

                    await _expenseDb.UpdateItemAsync(SelectedExpense);

                    await Shell.Current.DisplayAlertAsync("Success", "Expense updated successfully.", "OK");
                }

                // Reload UI AFTER save
                await LoadExpense(SelectedCategory);

                // ✅ Sync ONLY after successful save
                await new HasInternet().TryPushAsync(_su.firebaseId, _syncAllService);

                ResetForm(keepCategory: true);
                IsForm = false;
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync(
                    "Error",
                    $"An error occurred while saving the expense: {ex.Message}",
                    "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private void CancelForm()
        {
            ResetForm(keepCategory: true);
            IsForm = false;
        }

        private void ResetForm(bool keepCategory = true)
        {
            SelectedExpense = null;

            if (!keepCategory)
                SelectedCategory = null;

            GetExpenseNote = string.Empty;
            GetExpenseAmount = 0;
            GetExpenseDate = DateTime.Today;

            IsCreating = false;
            ManageExpense = "Create Expense";
        }

        partial void OnSelectedCategoryChanged(PeriodBudgetInfoDto? value)
        {
            if (value == null)
                return;

            if (LoadExpenseCommand.CanExecute(value))
                LoadExpenseCommand.Execute(value);
        }
    }
}