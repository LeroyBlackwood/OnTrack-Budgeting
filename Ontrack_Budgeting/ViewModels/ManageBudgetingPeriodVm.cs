using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OnTrack_Budgeting.Helper;
using OnTrack_Budgeting.Helper.SyncAllHelperService;
using OnTrack_Budgeting.IServices;
using OnTrack_Budgeting.Models.BudgetModel.IncomeModel;
using OnTrack_Budgeting.SessionHandler;
using OnTrack_Budgeting.Views;
using System.Collections.ObjectModel;

namespace OnTrack_Budgeting.ViewModels
{
    public partial class ManageBudgetingPeriodVm : BaseVM
    {
        [ObservableProperty]
        private DateTime startDate;

        [ObservableProperty]
        private DateTime endDate;

        [ObservableProperty]
        private ObservableCollection<PeriodDto> budgetingPeriodEntries = new();

        [ObservableProperty]
        private PeriodDto? selectedBudgetingPeriod;

        private readonly SessionUser _su;
        private readonly IService<BudgetingPeriod> _db;
        private readonly Loader _load;
        private readonly SyncAllService _syncAllService;

        public ManageBudgetingPeriodVm(SessionUser su, IService<BudgetingPeriod> db, Loader load,
            SyncAllService syncAllService)
        {
            _su = su;
            _db = db;
            _load = load;
            _syncAllService = syncAllService;
            Title = "Manage Budget Period";
            StartDate = defaultStartDate;
            EndDate = defaultEndDate;

            InitializeCommand.Execute(null);


        }

        [RelayCommand]
        private async Task Initialize() 
        {
            BudgetingPeriodEntries.Clear();
            var getPeriod = await _load.LoadBudgetPeriods();

            if(getPeriod == null || getPeriod.Count <= 0)
            {
                AddBudgetPeriod();
                return;
            }

            foreach (var period in getPeriod)
                BudgetingPeriodEntries.Add(period);
            Title = "Budget Periods";


        }

        // Save Budget Period
        [RelayCommand]
        private async Task SaveBudgetingPeriod()
        {
            if (IsBusy)
                return;

            try
            {
                IsBusy = true;

                if (StartDate > EndDate)
                {
                    await Shell.Current.DisplayAlertAsync(
                        "Invalid Dates",
                        "'Start' date cannot be after 'End' date.",
                        "OK");
                    return;
                }

                var getAll = await _load.LoadBudgetPeriods();

                if (getAll != null && getAll.Count > 0)
                {
                    foreach (var period in getAll)
                    {
                        if (SelectedBudgetingPeriod != null &&
                            period.PeriodId == SelectedBudgetingPeriod.PeriodId)
                            continue;

                        if (StartDate < period.PeriodEnd && EndDate > period.PeriodStart)
                        {
                            await Shell.Current.DisplayAlertAsync(
                                "Date Conflict",
                                "The selected dates overlap with an existing budgeting period.",
                                "OK");
                            return;
                        }

                        if (EndDate == period.PeriodStart || StartDate == period.PeriodEnd ||
                            StartDate == period.PeriodStart || EndDate == period.PeriodEnd)
                        {
                            await Shell.Current.DisplayAlertAsync(
                                "Date Conflict",
                                "Dates cannot match an existing period boundary.",
                                "OK");
                            return;
                        }
                    }
                }

                // ================= UPDATE =================
                if (SelectedBudgetingPeriod != null)
                {
                    var existingPeriod =
                        await _db.GetItemByIdAsync(SelectedBudgetingPeriod.PeriodId);

                    if (existingPeriod == null)
                    {
                        await Shell.Current.DisplayAlertAsync(
                            "Error",
                            "The budgeting period does not exist.",
                            "OK");
                        return;
                    }

                    existingPeriod.PeriodStart = StartDate.Date;
                    existingPeriod.PeriodEnd = EndDate.Date;
                    existingPeriod.UpdatedAtUtc = DateTime.UtcNow;
                    existingPeriod.IsActive = IsActive;

                    // ✅ REQUIRED FOR SYNC
                    existingPeriod.IsDirty = true;

                    await _db.UpdateItemAsync(existingPeriod);

                    // ✅ Sync AFTER update
                    await new HasInternet().TryPushAsync(_su.firebaseId, _syncAllService);

                    await Shell.Current.DisplayAlertAsync(
                        "Success",
                        "Budgeting Period updated.",
                        "OK");

                    Reset();
                    IsForm = false;
                    await Initialize();
                    return;
                }

                // ================= CREATE =================
                var newBudgetingPeriod = new BudgetingPeriod
                {
                    Id = Guid.NewGuid().ToString(),
                    UserId = _su.Id,
                    PeriodStart = StartDate.Date,
                    PeriodEnd = EndDate.Date,
                    IsActive = IsActive,
                    CreatedAtUtc = DateTime.UtcNow,

                    // ✅ REQUIRED FOR SYNC
                    IsDeleted = false,
                    IsDirty = true,
                    UpdatedAtUtc = DateTime.UtcNow
                };

                await _db.AddItemAsync(newBudgetingPeriod);

                // ✅ Sync AFTER create
                await new HasInternet().TryPushAsync(_su.firebaseId, _syncAllService);

                await Shell.Current.DisplayAlertAsync(
                    "Success",
                    "New Budgeting Period saved.",
                    "OK");

                Reset();
                IsForm = false;
                await Initialize();
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync(
                    "Error",
                    $"An error occurred while saving the budgeting period: {ex.Message}",
                    "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }
        [RelayCommand]
        private void AddBudgetPeriod()
        {
            Title = "Creating New Budget Period";
            IsCreating = true;
            Reset();
            IsForm = true;
        }

        [RelayCommand]
        private async Task NavToManageBudgetPage() =>
            await Shell.Current.GoToAsync(nameof(ManageBudgetPage));

        [RelayCommand]
        private async Task EditBudgetingPeriod(PeriodDto period)
        {
            Title = "Editing Budget Period";

            if (period == null)
                return;

            var getperiod = await _db.GetItemByIdAsync(period.PeriodId);

            if (getperiod == null) return;

            IsCreating = false;
            SelectedBudgetingPeriod = period;
            StartDate = getperiod.PeriodStart;
            EndDate = getperiod.PeriodEnd;
            IsActive = getperiod.IsActive;
            IsForm = true;
        }

        [RelayCommand]
        private async Task DeleteBudgetingPeriod()
        {
            if (SelectedBudgetingPeriod == null)
            {
                await Shell.Current.DisplayAlertAsync(
                    "Error",
                    "Please select a budgeting period first.",
                    "OK");
                return;
            }

            var confirm = await Shell.Current.DisplayAlertAsync(
                "Confirm Delete",
                "Are you sure you want to delete this budgeting period?",
                "Yes",
                "No");

            if (!confirm)
                return;

            if (IsBusy) return;

            try
            {
                IsBusy = true;

                var getperiod =
                    await _db.GetItemByIdAsync(SelectedBudgetingPeriod.PeriodId);

                if (getperiod == null)
                {
                    await Shell.Current.DisplayAlertAsync(
                        "Error",
                        "The budgeting period could not be found.",
                        "OK");
                    return;
                }

                var getIncome = await _load.LoadPeriodIncomes(SelectedBudgetingPeriod);
                var getExpense = await _load.LoadBudgetsByCategories(SelectedBudgetingPeriod);

                if ((getIncome.Item1 != null && getIncome.Item1.Count > 0) ||
                    (getExpense.Any(x => x.CategoryBudgetForPeriod > 0)))
                {
                    await Shell.Current.DisplayAlertAsync(
                        "Error",
                        "This period has incomes or expenses and cannot be deleted.",
                        "OK");
                    return;
                }

                // ✅ Soft delete instead of hard delete
                getperiod.IsDeleted = true;
                getperiod.IsDirty = true;
                getperiod.UpdatedAtUtc = DateTime.UtcNow;

                await _db.UpdateItemAsync(getperiod);

                // ✅ Sync AFTER delete
                await new HasInternet().TryPushAsync(_su.firebaseId, _syncAllService);

                await Shell.Current.DisplayAlertAsync(
                    "Deleted",
                    "The budgeting period has been deleted successfully.",
                    "OK");

                Reset();
                IsForm = false;
                await Initialize();
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync(
                    "Error",
                    $"An error occurred while deleting: {ex.Message}",
                    "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }
        [RelayCommand]
        private async Task Cancel()
        {
            await Initialize();
            IsForm = false;
            Reset();
            
        }

        private void Reset()
        {
            SelectedBudgetingPeriod = null;
            StartDate = defaultStartDate;
            EndDate = defaultEndDate;
            IsActive = true;
        }

        
    }
}