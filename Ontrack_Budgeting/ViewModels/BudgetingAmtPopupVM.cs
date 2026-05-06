using CommunityToolkit.Maui.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OnTrack_Budgeting.Helper;
using OnTrack_Budgeting.Helper.SyncAllHelperService;
using OnTrack_Budgeting.IServices;
using OnTrack_Budgeting.Models.BudgetModel.ExpensesModel;
using OnTrack_Budgeting.Models.BudgetModel.IncomeModel;
using OnTrack_Budgeting.Services;
using OnTrack_Budgeting.SessionHandler;
using System.Collections.ObjectModel;

namespace OnTrack_Budgeting.ViewModels.BudgetVMs
{
    public partial class BudgetingAmtPopupVM : BaseVM
    {
        [ObservableProperty] private CategoryBudget? editingCategoryBudget = null;
        [ObservableProperty] private ObservableCollection<PeriodDto> budgetingPeriods = [];

        [ObservableProperty] private PeriodBudgetInfoDto? selectedCategory = null;
        [ObservableProperty] private PeriodDto? selectedBudgetingPeriod = null;

        [ObservableProperty] private decimal getBudgetedAmount = 0;

        private readonly Popup _popup;
        private readonly SessionUser _su;
        private readonly IService<CategoryBudget> _BudgetingAmtDb;
        private readonly IService<BudgetingPeriod> _periodDb;
        private readonly PeriodBudgetInfoDto _cat;
        private readonly IService<Category> _categoryDb;
        private readonly SyncAllService _syncAllService;

        public BudgetingAmtPopupVM(
            Popup popup,
            SessionUser su,
            IService<BudgetingPeriod> budgetingPeriodDb,
            IService<CategoryBudget> budgetingAmt,
            PeriodBudgetInfoDto cat,
            IService<Category> categoryDb,
            SyncAllService syncAllService)
        {
            _popup = popup;
            _su = su;
            _BudgetingAmtDb = budgetingAmt;
            _periodDb = budgetingPeriodDb;
            _syncAllService = syncAllService;
            _cat = cat;
            _categoryDb = categoryDb;

            SaveImage = "save.jpg";
            Cancel_ = "cancel.jpg";
            Delbtn = "delbtn.png";

            SetCategoryBudgetCommand.Execute(cat);
        }

        [RelayCommand]
        private async Task SetCategoryBudget(PeriodBudgetInfoDto? budgetedAmt)
        {
            if (budgetedAmt == null)
            {
                await Shell.Current.DisplayAlertAsync("Error", "No budget was selected.", "Ok");
                return;
            }

            SelectedCategory = new PeriodBudgetInfoDto
            {
                CategoryBudgetForPeriod = budgetedAmt.CategoryBudgetForPeriod,
                CategoryId = budgetedAmt.CategoryId,
                CategoryName = budgetedAmt.CategoryName,
                BudgetId = budgetedAmt.BudgetId,
                IsBudgeted = budgetedAmt.IsBudgeted,
                IsNotBudgeted = budgetedAmt.IsNotBudgeted,
                PeriodId = budgetedAmt.PeriodId
            };

            BudgetingPeriods.Clear(); // ✅ prevent duplicates

            var periodList = await _periodDb.GetItemsForUserAsync(_su.Id) ?? [];

            var activePeriods = periodList.Where(x => !x.IsDeleted).ToList();

            if (activePeriods.Count == 0)
            {
                await Shell.Current.DisplayAlertAsync("Error", "No budgeting period found.", "Ok");
                return;
            }

            foreach (var activePeriod in activePeriods)
            {
                BudgetingPeriods.Add(new PeriodDto
                {
                    BudgetPeriod = $"{activePeriod.PeriodStart:yyyy-MMM-dd} - {activePeriod.PeriodEnd:yyyy-MMM-dd}",
                    PeriodEnd = activePeriod.PeriodEnd,
                    PeriodId = activePeriod.Id,
                    PeriodStart = activePeriod.PeriodStart
                });
            }

            SelectedBudgetingPeriod =
                BudgetingPeriods.FirstOrDefault(x => x.PeriodId.Equals(budgetedAmt.PeriodId));

            IsCreating = !SelectedCategory.IsBudgeted;
            Title = IsCreating ? "Add Budget" : "Edit Budget";
        }

        [RelayCommand]
        private void Cancel()
        {
            _popup.Close(null);
        }

        [RelayCommand]
        private async Task Save()
        {
            if (IsBusy) return;

            if (SelectedCategory?.CategoryBudgetForPeriod <= 0)
            {
                await Shell.Current.DisplayAlertAsync(
                    "Invalid",
                    "Budgeting Amount must be greater than 0!",
                    "OK");
                return;
            }

            try
            {
                IsBusy = true;

                if (SelectedBudgetingPeriod == null || SelectedCategory == null)
                {
                    await Shell.Current.DisplayAlertAsync(
                        "Invalid",
                        "Budget Period or Category cannot be empty!",
                        "OK");
                    return;
                }

                // ================= UPDATE =================
                if (IsEditing)
                {
                    var existing = await _BudgetingAmtDb.GetItemByIdAsync(SelectedCategory.BudgetId!);

                    if (existing == null)
                    {
                        await Shell.Current.DisplayAlertAsync("Error", "Budget not found.", "OK");
                        return;
                    }

                    existing.BudgetPeriodId = SelectedBudgetingPeriod.PeriodId;
                    existing.CategoryId = SelectedCategory.CategoryId!;
                    existing.BudgetAmount = SelectedCategory.CategoryBudgetForPeriod;

                    // ✅ REQUIRED FOR SYNC
                    existing.IsDirty = true;
                    existing.UpdatedAtUtc = DateTime.UtcNow;

                    await _BudgetingAmtDb.UpdateItemAsync(existing);

                    // ✅ Sync AFTER update
                    await new HasInternet().TryPushAsync(_su.firebaseId, _syncAllService);

                    await Shell.Current.DisplayAlertAsync("Success", "Category updated successfully.", "OK");
                    _popup.Close(existing);
                    return;
                }

                // ================= CREATE =================
                var newBudgetAmt = new CategoryBudget
                {
                    CategoryId = SelectedCategory.CategoryId!,
                    BudgetPeriodId = SelectedBudgetingPeriod.PeriodId,
                    BudgetAmount = SelectedCategory.CategoryBudgetForPeriod,

                    // ✅ REQUIRED FOR SYNC
                    IsDeleted = false,
                    IsDirty = true,
                    UpdatedAtUtc = DateTime.UtcNow
                };

                await _BudgetingAmtDb.AddItemAsync(newBudgetAmt);

                // ✅ Sync AFTER create
                await new HasInternet().TryPushAsync(_su.firebaseId, _syncAllService);

                await Shell.Current.DisplayAlertAsync("Success", "Budgeting Amount saved successfully.", "OK");
                _popup.Close(newBudgetAmt);
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync(
                    "Error",
                    $"Failed to save Budgeting Amount: {ex.Message}",
                    "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task Delete()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;

                if (SelectedCategory == null)
                {
                    await Shell.Current.DisplayAlertAsync("Error", "No Budget was selected.", "Ok");
                    return;
                }

                var query = await Shell.Current.DisplayAlertAsync(
                    "Delete",
                    "Are you sure you want to delete the selected budget?",
                    "Ok",
                    "Cancel");

                if (!query)
                    return;

                var getBudget = await _BudgetingAmtDb.GetItemByIdAsync(SelectedCategory.BudgetId!);

                if (getBudget == null)
                {
                    await Shell.Current.DisplayAlertAsync("Error", "No Budget was found.", "Ok");
                    return;
                }

                // Soft delete
                getBudget.IsDeleted = true;
                getBudget.IsDirty = true;
                getBudget.UpdatedAtUtc = DateTime.UtcNow;

                var result = await _BudgetingAmtDb.UpdateItemAsync(getBudget);

                if (result > 0)
                {
                    // ✅ Sync AFTER delete
                    await new HasInternet().TryPushAsync(_su.firebaseId, _syncAllService);

                    await Shell.Current.DisplayAlertAsync("Success", "Budget deleted successfully.", "Ok");
                    _popup.Close(true);
                }
                else
                {
                    await Shell.Current.DisplayAlertAsync("Error", "Budget could not be deleted.", "Ok");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync(
                    "Error",
                    $"Something went wrong. Budget could not be deleted.\n{ex.Message}",
                    "Ok");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}