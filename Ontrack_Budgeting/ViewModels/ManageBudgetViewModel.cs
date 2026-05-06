using CommunityToolkit.Maui.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OnTrack_Budgeting.Helper;
using OnTrack_Budgeting.Helper.SyncAllHelperService;
using OnTrack_Budgeting.IServices;
using OnTrack_Budgeting.Models.BudgetModel.ExpensesModel;
using OnTrack_Budgeting.Models.BudgetModel.IncomeModel;
using OnTrack_Budgeting.SessionHandler;
using OnTrack_Budgeting.Views;
using OnTrack_Budgeting.Views.BudgetViews;
using OnTrack_Budgeting.Views.IncomeViews;
using SQLite;
using System.Collections.ObjectModel;

namespace OnTrack_Budgeting.ViewModels
{
    public partial class ManageBudgetViewModel : BaseVM
    {
        // Period 
        [ObservableProperty] private ObservableCollection<PeriodDto> budgetingPeriods = [];
        [ObservableProperty] private PeriodDto? selectedBudgetingPeriod = null;

        // Budget
        [ObservableProperty] private ObservableCollection<PeriodBudgetInfoDto> categoryBudget = [];
        [ObservableProperty] private PeriodBudgetInfoDto? selectedCategory = null;

        // Income
        [ObservableProperty] private ObservableCollection<IncomeDto> incomeSource = [];
        [ObservableProperty] private IncomeDto? selectedIncomeSource = null;

        [ObservableProperty] private decimal totalIncome = decimal.Zero;
        [ObservableProperty] private decimal totalBudgeted = decimal.Zero;
        [ObservableProperty] private decimal remaindingAmount = decimal.Zero;

        // Progress
        [ObservableProperty] private string progressText = "0%";
        [ObservableProperty] private decimal progressValue = decimal.Zero;

        private readonly IService<IncomeSource_> _incomeSourceDb;
        private readonly IIncomeService _incomeWithSource;
        private readonly IExpenseService _expenseService;
        private readonly IService<Category> _categoryDb;
        private readonly SessionUser _su;

        private readonly IService<BudgetingPeriod> _budgetingPeriodDb;
        private readonly IService<CategoryBudget> _budgetedAmtDb;
        private readonly IBudgetedAmtService _budgetedAmtService;
        private readonly Loader _load;
        private readonly SyncAllService _syncAllService;

        public ManageBudgetViewModel(
            IExpenseService expenseService,
            IIncomeService incomeWithSource,
            IBudgetedAmtService budgetedAmtService,

            IService<IncomeSource_> incomeSourceDb,
            IService<Category> categoryDb,
            IService<CategoryBudget> budgetedAmtDb,
            IService<BudgetingPeriod> budgetingPeriodDb,

            SyncAllService syncAllService,
            Loader load,

            SessionUser sessionUser)
        {
            _load = load;
            _expenseService = expenseService;
            _su = sessionUser;
            _categoryDb = categoryDb;
            _incomeSourceDb = incomeSourceDb;
            _budgetingPeriodDb = budgetingPeriodDb;
            _incomeWithSource = incomeWithSource;
            _budgetedAmtDb = budgetedAmtDb;
            _budgetedAmtService = budgetedAmtService;
            _syncAllService = syncAllService;

            Title = "Manage Budget";
            Createperiod = "createperiod.jpg";

            InitializeCommand.Execute(null);
        }

        [RelayCommand]
        private async Task Initialize()
        {
            if (IsBusy)
                return;

            try
            {
                IsBusy = true;

                ClearCollections();

                await LoadPeriods();
                SetSelectedBudgetingPeriod();

                // This is a READ/load method.
                // Do not call TryPushAsync here.
                // Sync should only happen after add/update/delete.

               // if (SelectedBudgetingPeriod != null)
                    //await LoadBudget(SelectedBudgetingPeriod);

            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync(
                    "Error",
                    $"Failed to load budget data.\n\n{ex.Message}",
                    "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void ClearCollections()
        {
            CategoryBudget.Clear();
            BudgetingPeriods.Clear();
            IncomeSource.Clear();

            TotalIncome = decimal.Zero;
            TotalBudgeted = decimal.Zero;
            RemaindingAmount = decimal.Zero;
            ProgressValue = decimal.Zero;
            ProgressText = "0%";
        }

        private async Task LoadPeriods()
        {
            var periods = await _load.LoadBudgetPeriods();

            if (periods == null)
                return;

            foreach (var period in periods)
            {
                BudgetingPeriods.Add(period);
            }
        }

        private void SetSelectedBudgetingPeriod()
        {
            var today = DateTime.Today;

            if (!BudgetingPeriods.Any())
            {
                SelectedBudgetingPeriod = null;
                TotalIncome = 0;
                return;
            }

            SelectedBudgetingPeriod = BudgetingPeriods.FirstOrDefault(x =>
                x.PeriodStart.Date <= today &&
                x.PeriodEnd.Date >= today)
                ?? BudgetingPeriods.First();
        }

        [RelayCommand]
        private async Task DisplayIncomes()
        {
            await Shell.Current.GoToAsync(nameof(ViewIncome));
        }

        [RelayCommand]
        private async Task PopupToCreateorEditCategory()
        {
            var popup = new CategoryPopup(
                _su,
                _categoryDb,
                _syncAllService,
                null);

            var result = await Shell.Current.CurrentPage.ShowPopupAsync(popup);

            if (result is Category && SelectedBudgetingPeriod != null)
                await LoadBudget(SelectedBudgetingPeriod);
        }

        [RelayCommand]
        private async Task CreateBudgetingAmt(PeriodBudgetInfoDto cat)
        {
            if (cat == null)
                return;

            var popup = new BudgetingAmtPopup(
                _su,
                _budgetedAmtDb,
                cat,
                _categoryDb,
                _budgetedAmtService,
                _budgetingPeriodDb,
                _syncAllService);

            var result = await Shell.Current.CurrentPage.ShowPopupAsync(popup);

            if (result is CategoryBudget && SelectedBudgetingPeriod != null)
                await LoadBudget(SelectedBudgetingPeriod);
        }

        [RelayCommand]
        private async Task EditBudgetingAmt(PeriodBudgetInfoDto cat)
        {
            if (cat == null || string.IsNullOrWhiteSpace(cat.BudgetId))
                return;

            var budgetamt = await _budgetedAmtDb.GetItemByIdAsync(cat.BudgetId);

            if (budgetamt == null)
            {
                await Shell.Current.DisplayAlertAsync(
                    "Error",
                    "Budget amount could not be found.",
                    "OK");
                return;
            }

            var popup = new BudgetingAmtPopup(
                _su,
                _budgetedAmtDb,
                cat,
                _categoryDb,
                _budgetedAmtService,
                _budgetingPeriodDb,
                _syncAllService);

            await Shell.Current.CurrentPage.ShowPopupAsync(popup);

            if (SelectedBudgetingPeriod != null)
                await LoadBudget(SelectedBudgetingPeriod);
        }

        [RelayCommand]
        private async Task CreatePeriod()
        {
            await Shell.Current.GoToAsync(nameof(ManageBudgetingPeriod));
        }

        [RelayCommand]
        private async Task EditCategory(PeriodBudgetInfoDto? category)
        {
            if (category == null || string.IsNullOrWhiteSpace(category.CategoryId))
                return;

            var cat = await _categoryDb.GetItemByIdAsync(category.CategoryId);

            if (cat == null)
            {
                await Shell.Current.DisplayAlertAsync(
                    "Error",
                    "Category could not be found.",
                    "OK");
                return;
            }

            var budgets = await _budgetedAmtService.GetBudgetedAmtByCategoryId(category.CategoryId);

            cat.CategoryBudget = new List<CategoryBudget>();

            if (budgets != null)
            {
                foreach (var budget in budgets)
                {
                    if (!budget.IsDeleted)
                        cat.CategoryBudget.Add(budget);
                }
            }

            var popup = new CategoryPopup(
                _su,
                _categoryDb,
                _syncAllService,
                cat);

            await Shell.Current.CurrentPage.ShowPopupAsync(popup);

            if (SelectedBudgetingPeriod != null)
                await LoadBudget(SelectedBudgetingPeriod);
        }

        [RelayCommand]
        private async Task CreateCategory()
        {
            var popup = new CategoryPopup(
                _su,
                _categoryDb,
                _syncAllService,
                null);

            await Shell.Current.CurrentPage.ShowPopupAsync(popup);

            if (SelectedBudgetingPeriod != null)
                await LoadBudget(SelectedBudgetingPeriod);
        }

        [RelayCommand]
        private async Task GotToViewExpense(PeriodBudgetInfoDto category)
        {
            SelectedCategory = category;

            if (SelectedCategory == null)
            {
                await Shell.Current.DisplayAlertAsync("Error", "No Category was found", "Ok");
                return;
            }

            if (string.IsNullOrEmpty(SelectedCategory.BudgetId))
            {
                await Shell.Current.DisplayAlertAsync("Error", "No Budget was found", "Ok");
                return;
            }

            await Shell.Current.GoToAsync(nameof(ViewExpense), new Dictionary<string, object>
            {
                { "GetCategory", SelectedCategory }
            });
        }

        private async Task LoadBudget(PeriodDto? value)
        {
            try
            {
                CategoryBudget.Clear();
                IncomeSource.Clear();

                TotalIncome = 0;
                TotalBudgeted = 0;
                RemaindingAmount = 0;
                ProgressValue = 0;
                ProgressText = "0%";

                if (value == null || string.IsNullOrWhiteSpace(value.PeriodId))
                    return;

                var incomeResult = await _load.LoadPeriodIncomes(value);

                if (incomeResult.Item1 != null)
                {
                    foreach (var income in incomeResult.Item1
                                 .GroupBy(x => x.IncomeId)
                                 .Select(g => g.First()))
                    {
                        IncomeSource.Add(income);
                    }
                }

                var categoryResult = await _load.LoadBudgetsByCategories(value);

                if (categoryResult != null)
                {
                    foreach (var category in categoryResult
                                 .GroupBy(x => x.CategoryId)
                                 .Select(g => g.First()))
                    {
                        CategoryBudget.Add(category);
                    }
                }

                TotalIncome = IncomeSource.Sum(x => x.IncomeAmount);
                TotalBudgeted = CategoryBudget.Sum(x => x.CategoryBudgetForPeriod);
                RemaindingAmount = TotalIncome - TotalBudgeted;

                if (TotalIncome > 0)
                {
                    ProgressValue = TotalBudgeted / TotalIncome;
                    ProgressText = $"{ProgressValue:P0}";
                }
                else
                {
                    ProgressValue = 0;
                    ProgressText = "0%";
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync(
                    "Error",
                    $"Failed to load budget data.\n\n{ex.Message}",
                    "OK");
            }
        }

        [RelayCommand]
        private async Task LogoutFromApp()
        {
            var confirm = await Shell.Current.DisplayAlertAsync(
                "Confirm Logout",
                "Are you sure you want to log out?",
                "Yes",
                "No");

            if (confirm)
            {
                _su.Logout();
                await Shell.Current.GoToAsync(nameof(LoginPage));
            }
        }

        partial void OnSelectedBudgetingPeriodChanged(PeriodDto? value)
{
    if (value == null)
        return;

    MainThread.BeginInvokeOnMainThread(async () =>
    {
        await LoadBudget(value);
    });
}
    }
}