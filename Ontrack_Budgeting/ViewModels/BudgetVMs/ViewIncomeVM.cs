using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OnTrack_Budgeting.Helper;
using OnTrack_Budgeting.Helper.SyncAllHelperService;
using OnTrack_Budgeting.IServices;
using OnTrack_Budgeting.Models.BudgetModel.ExpensesModel;
using OnTrack_Budgeting.Models.BudgetModel.IncomeModel;
using OnTrack_Budgeting.Services;
using OnTrack_Budgeting.SessionHandler;
using OnTrack_Budgeting.Views;
using System.Collections.ObjectModel;
using static OnTrack_Budgeting.Helper.Loader;

namespace OnTrack_Budgeting.ViewModels.BudgetVMs
{
    public partial class ViewIncomeVM : BaseVM
    {
        // Periods
        [ObservableProperty] private ObservableCollection<PeriodDto> budgetingPeriods = [];
        [ObservableProperty] private PeriodDto? selectedBudgetingPeriod = null;

        // Incomes
        [ObservableProperty] private ObservableCollection<IncomeDto> incomeInfos = [];
        [ObservableProperty] private IncomeDto? selectedIncomeInfo = null;

        // Income sources
        [ObservableProperty] private ObservableCollection<IncomeSourceDto> incomeSources = [];
        [ObservableProperty] private IncomeSourceDto? selectedIncomeSource = null;

        // UI state properties
        [ObservableProperty] private string saveImage = "";
        [ObservableProperty] private string viewdetailsImage = "";

        [ObservableProperty] private string addBtn = "";
        [ObservableProperty] private string editBtn = "";
        [ObservableProperty] private string delBtn = "";

        [ObservableProperty] private string mBudget = "";

        // Income form fields
        [ObservableProperty] private string getIncomeSource = "";
        [ObservableProperty] private decimal getAmount = 0;
        [ObservableProperty] private DateTime getIncomeDate = DateTime.Today;

        private readonly IService<Income> _incomeDb;
        private readonly IIncomeService _incomeWithSource;
        private readonly IBudgetedAmtService _budgetedAmtService;
        private readonly IService<IncomeSource_> _incomeSourceService;
        private readonly IService<BudgetingPeriod> _budgetingPeriodDb;
        private readonly SessionUser _su;
        private readonly Loader _load;
        private readonly SyncAllService _syncAllService;

        public ViewIncomeVM(
            IService<Income> incomeDb,
            IIncomeService incomeWithSource,
            IService<IncomeSource_> incomeSourceService,
            IService<BudgetingPeriod> budgetingPeriodDb,
            IBudgetedAmtService budgetedAmtService,
            Loader load,
            SyncAllService syncAllService,
            SessionUser su)
        {
            _incomeDb = incomeDb;
            _su = su;
            _incomeSourceService = incomeSourceService;
            _incomeWithSource = incomeWithSource;
            _budgetedAmtService = budgetedAmtService;
            _budgetingPeriodDb = budgetingPeriodDb;
            _load = load;
            _syncAllService = syncAllService;

            Title = "View Incomes";

            SaveImage = "save.jpg";
            ViewdetailsImage = "viewdetails.jpg";
            AddBtn = "addnew.png";
            EditBtn = "editbtn.jpg";
            DelBtn = "delbtn.png";
            MBudget = "managebudget.jpg";

            InitializeCommand.Execute(null);
        }

        // Loads all budgeting periods, incomes, and income sources.
        // This is a READ operation, so Firebase sync should NOT run here.
        [RelayCommand]
        private async Task Initialize()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;

                BudgetingPeriods.Clear();
                IncomeInfos.Clear();

                var getPeriods = await _load.LoadBudgetPeriods();

                foreach (var period in getPeriods)
                {
                    BudgetingPeriods.Add(period);

                    var getIncome = await _load.LoadPeriodIncomes(period);

                    foreach (var income in getIncome.Item1)
                    {
                        IncomeInfos.Add(income);
                    }
                }

                await LoadIncomeSource();

                IsForm = IsCreating = !IncomeInfos.Any();
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync(
                    "Error",
                    $"An error occurred while loading incomes: {ex.Message}",
                    "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        // Loads income sources only.
        // No sync here because this method only reads from the database.
        private async Task LoadIncomeSource()
        {
            IncomeSources.Clear();

            var sources = await _load.LoadIncomeSources();

            foreach (var source in sources)
                IncomeSources.Add(source);
        }

        [RelayCommand]
        private async Task ManageLoan()
        {
            await Shell.Current.GoToAsync(nameof(ManageBudgetPage));
        }

        // Shows the income creation form.
        [RelayCommand]
        private void AddIncome()
        {
            SelectedIncomeInfo = null;
            SelectedIncomeSource = null;

            GetIncomeDate = DateTime.Today;
            GetAmount = 0;

            IsCreating = true;
            IsForm = true;
        }

        // Shows the income editing form and loads selected income values.
        [RelayCommand]
        private void EditIncome(IncomeDto income)
        {
            if (income == null)
                return;

            SelectedIncomeInfo = income;

            IsCreating = false;

            GetIncomeDate = SelectedIncomeInfo.IncomeDate;
            GetAmount = SelectedIncomeInfo.IncomeAmount;

            SelectedBudgetingPeriod =
                BudgetingPeriods.FirstOrDefault(x =>
                    x.PeriodId.Equals(SelectedIncomeInfo.IncomePeriodId));

            SelectedIncomeSource =
                IncomeSources.FirstOrDefault(x =>
                    x.IncomeSourceId.Equals(SelectedIncomeInfo.IncomeSourceId));

            IsForm = true;
        }

        // Soft deletes the income.
        // Sync runs only after the local update succeeds.
        [RelayCommand]
        private async Task DeleteIncome(IncomeDto income)
        {
            if (income == null || IsBusy)
                return;

            bool query = await Shell.Current.DisplayAlertAsync(
                "Delete",
                "Are you sure you want to delete the selected income?",
                "Yes",
                "No");

            if (!query)
                return;

            try
            {
                IsBusy = true;

                var get = await _incomeDb.GetItemByIdAsync(income.IncomeId);

                if (get == null)
                {
                    await Shell.Current.DisplayAlertAsync(
                        "Error",
                        "Selected income could not be found.",
                        "OK");
                    return;
                }

                get.IsDeleted = true;
                get.IsDirty = true;
                get.UpdatedAtUtc = DateTime.UtcNow;

                await _incomeDb.UpdateItemAsync(get);

                // Sync only after successful local delete.
                await new HasInternet().TryPushAsync(_su.firebaseId, _syncAllService);

                await Shell.Current.DisplayAlertAsync(
                    "Success",
                    "Income deleted successfully!",
                    "OK");

                await Initialize();
                ResetForm();
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync(
                    "Error",
                    $"An error occurred while deleting the income: {ex.Message}",
                    "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        // Adds a new income source.
        [RelayCommand]
        private async Task AddNewIncomeSource()
        {
            if (IsBusy) return;

            var getIncomeSource = await Shell.Current.DisplayPromptAsync(
                "Add New Income Source",
                "Enter the name of the new income source:",
                "OK",
                "Cancel",
                "Income Source Name");

            if (string.IsNullOrWhiteSpace(getIncomeSource))
                return;

            try
            {
                IsBusy = true;

                getIncomeSource = getIncomeSource.Trim();

                var incomeSource = await _incomeSourceService.GetItemsForUserAsync(_su.Id);

                if (incomeSource != null &&
                    incomeSource.Any(s =>
                        s.SourceName.Equals(getIncomeSource, StringComparison.OrdinalIgnoreCase) &&
                        !s.IsDeleted))
                {
                    await Shell.Current.DisplayAlertAsync(
                        "Duplicate Source",
                        "An income source with the same name already exists. Please choose a different name.",
                        "OK");

                    return;
                }

                var newSource = new IncomeSource_
                {
                    SourceName = getIncomeSource,
                    UserId = _su.Id,

                    // Required for Firebase sync.
                    IsDeleted = false,
                    IsDirty = true,
                    UpdatedAtUtc = DateTime.UtcNow
                };

                await _incomeSourceService.AddItemAsync(newSource);

                // Sync only after successful local insert.
                await new HasInternet().TryPushAsync(_su.firebaseId, _syncAllService);

                await Shell.Current.DisplayAlertAsync(
                    "Success",
                    "Income source added successfully!",
                    "OK");

                await LoadIncomeSource();
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync(
                    "Error",
                    $"An error occurred while adding the income source: {ex.Message}",
                    "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        // Deletes selected income source.
        // If incomes are attached, user can choose to soft delete those incomes too.
        [RelayCommand]
        private async Task DeleteincomeSource()
        {
            if (SelectedIncomeSource == null)
            {
                await Shell.Current.DisplayAlertAsync(
                    "Error",
                    "No income source selected",
                    "OK");
                return;
            }

            if (IsBusy) return;

            bool query = await Shell.Current.DisplayAlertAsync(
                "Delete",
                "Are you sure you want to delete the selected income source?\nThis will also delete all associated incomes.",
                "Yes",
                "No");

            if (!query)
                return;

            try
            {
                IsBusy = true;

                var getSource = await _incomeSourceService.GetItemByIdAsync(
                    SelectedIncomeSource.IncomeSourceId);

                if (getSource == null)
                {
                    await Shell.Current.DisplayAlertAsync(
                        "Error",
                        "Selected income source could not be found.",
                        "OK");
                    return;
                }

                var incomesWithSource = await _incomeWithSource.GetIncomeByIncomeSourceId(
                    SelectedIncomeSource.IncomeSourceId);

                if (incomesWithSource != null && incomesWithSource.Count > 0)
                {
                    bool verify = await Shell.Current.DisplayAlertAsync(
                        "Delete Incomes",
                        $"There are {incomesWithSource.Count} incomes associated with this source. Do you want to delete them as well?",
                        "Yes",
                        "No");

                    if (!verify)
                    {
                        await Shell.Current.DisplayAlertAsync(
                            "Cancelled",
                            "Income source deletion cancelled. No changes were made.",
                            "OK");

                        return;
                    }

                    foreach (var income in incomesWithSource)
                    {
                        income.IsDeleted = true;
                        income.IsDirty = true;
                        income.UpdatedAtUtc = DateTime.UtcNow;

                        await _incomeDb.UpdateItemAsync(income);
                    }
                }

                getSource.IsDeleted = true;
                getSource.IsDirty = true;
                getSource.UpdatedAtUtc = DateTime.UtcNow;

                await _incomeSourceService.UpdateItemAsync(getSource);

                // Sync only after successful local delete/update.
                await new HasInternet().TryPushAsync(_su.firebaseId, _syncAllService);

                await Shell.Current.DisplayAlertAsync(
                    "Success",
                    "Income source deleted successfully!",
                    "OK");

                await LoadIncomeSource();
                await Initialize();
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync(
                    "Error",
                    $"An error occurred while deleting the income source: {ex.Message}",
                    "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        // Edits selected income source.
        [RelayCommand]
        private async Task EditIncomeSource()
        {
            if (SelectedIncomeSource == null)
                return;

            if (IsBusy) return;

            var get = await Shell.Current.DisplayPromptAsync(
                "Edit Income Source",
                "Update the name of the income source:",
                "OK",
                "Cancel",
                "Income Source Name",
                initialValue: SelectedIncomeSource.IncomeSourceName);

            if (string.IsNullOrWhiteSpace(get))
                return;

            get = get.Trim();

            if (SelectedIncomeSource.IncomeSourceName == get)
            {
                await Shell.Current.DisplayAlertAsync(
                    "No Change",
                    "Income source name was not changed!",
                    "OK");

                return;
            }

            try
            {
                IsBusy = true;

                var incomesource = await _incomeSourceService.GetItemByIdAsync(
                    SelectedIncomeSource.IncomeSourceId);

                if (incomesource == null)
                {
                    await Shell.Current.DisplayAlertAsync(
                        "Error",
                        "Selected income source could not be found.",
                        "OK");
                    return;
                }

                incomesource.SourceName = get;
                incomesource.IsDirty = true;
                incomesource.UpdatedAtUtc = DateTime.UtcNow;

                var result = await _incomeSourceService.UpdateItemAsync(incomesource);

                if (result > 0)
                {
                    // Sync only after successful local update.
                    await new HasInternet().TryPushAsync(_su.firebaseId, _syncAllService);

                    await Shell.Current.DisplayAlertAsync(
                        "Success",
                        "Income source updated successfully!",
                        "OK");

                    await LoadIncomeSource();
                    await Initialize();
                }
                else
                {
                    await Shell.Current.DisplayAlertAsync(
                        "Error",
                        "An error occurred while updating the income source.",
                        "OK");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync(
                    "Error",
                    $"An error occurred while updating the income source: {ex.Message}",
                    "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        // Returns to the income list view.
        [RelayCommand]
        private async Task ViewIncome()
        {
            IsForm = false;
            ResetForm();
            await Initialize();
        }

        // Saves a new income or updates an existing income.
        [RelayCommand]
        private async Task SaveIncome()
        {
            if (IsBusy) return;

            if (SelectedBudgetingPeriod == null ||
                string.IsNullOrWhiteSpace(SelectedBudgetingPeriod.PeriodId))
            {
                await Shell.Current.DisplayAlertAsync(
                    "Invalid Period",
                    "Please select a valid budgeting period.",
                    "OK");
                return;
            }

            if (SelectedIncomeSource == null ||
                string.IsNullOrWhiteSpace(SelectedIncomeSource.IncomeSourceId))
            {
                await Shell.Current.DisplayAlertAsync(
                    "Invalid Source",
                    "Please select a valid income source.",
                    "OK");
                return;
            }

            if (GetAmount <= 0)
            {
                await Shell.Current.DisplayAlertAsync(
                    "Invalid Amount",
                    "Please enter a valid amount greater than zero.",
                    "OK");
                return;
            }

            try
            {
                IsBusy = true;

                var source = await _incomeSourceService.GetItemByIdAsync(
                    SelectedIncomeSource.IncomeSourceId);

                if (source == null)
                {
                    await Shell.Current.DisplayAlertAsync(
                        "Invalid Source",
                        "The selected income source could not be found.",
                        "OK");
                    return;
                }

                // CREATE
                if (IsCreating)
                {
                    var newIncome = new Income
                    {
                        BudgetPeriodId = SelectedBudgetingPeriod.PeriodId,
                        IncomeSourceId = SelectedIncomeSource.IncomeSourceId,
                        Amount = GetAmount,
                        IncomeDate = GetIncomeDate,
                        IncomeSource = source,

                        // Required for Firebase sync.
                        IsDeleted = false,
                        IsDirty = true,
                        UpdatedAtUtc = DateTime.UtcNow
                    };

                    await _incomeDb.AddItemAsync(newIncome);

                    // Sync only after successful local insert.
                    await new HasInternet().TryPushAsync(_su.firebaseId, _syncAllService);

                    await Shell.Current.DisplayAlertAsync(
                        "Success",
                        "Income added successfully!",
                        "OK");

                    await Initialize();
                    ResetForm();
                    return;
                }

                // UPDATE
                if (IsEditing &&
                    SelectedIncomeSource != null &&
                    SelectedBudgetingPeriod != null &&
                    SelectedIncomeInfo != null)
                {
                    var existingIncome = await _incomeDb.GetItemByIdAsync(
                        SelectedIncomeInfo.IncomeId);

                    if (existingIncome == null)
                    {
                        await Shell.Current.DisplayAlertAsync(
                            "Error",
                            "Selected income could not be found.",
                            "OK");
                        return;
                    }

                    existingIncome.IncomeSourceId = SelectedIncomeSource.IncomeSourceId;
                    existingIncome.BudgetPeriodId = SelectedBudgetingPeriod.PeriodId;
                    existingIncome.IncomeSource = source;
                    existingIncome.Amount = GetAmount;
                    existingIncome.IncomeDate = GetIncomeDate;

                    // Required for Firebase sync.
                    existingIncome.IsDirty = true;
                    existingIncome.UpdatedAtUtc = DateTime.UtcNow;

                    await _incomeDb.UpdateItemAsync(existingIncome);

                    // Sync only after successful local update.
                    await new HasInternet().TryPushAsync(_su.firebaseId, _syncAllService);

                    await Shell.Current.DisplayAlertAsync(
                        "Success",
                        "Income updated successfully!",
                        "OK");

                    await Initialize();
                    ResetForm();
                    return;
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync(
                    "Error",
                    $"An error occurred while saving the income: {ex.Message}",
                    "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void ResetForm()
        {
            IsForm = false;

            SelectedIncomeInfo = null;
            SelectedIncomeSource = null;

            GetAmount = 0;
            GetIncomeDate = DateTime.Today;

            IsCreating = false;
        }
    }
}