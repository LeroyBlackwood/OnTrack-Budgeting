using CommunityToolkit.Maui.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OnTrack_Budgeting.Helper;
using OnTrack_Budgeting.Helper.SyncAllHelperService;
using OnTrack_Budgeting.IServices;
using OnTrack_Budgeting.Models.BudgetModel.ExpensesModel;
using OnTrack_Budgeting.SessionHandler; 
namespace OnTrack_Budgeting.ViewModels.BudgetVMs
{
    public partial class CategoryPopupVM : BaseVM
    {
        private readonly Popup _popup;
        private readonly SessionUser _su;
        private readonly IService<Category> _categoryDb;
        private readonly SyncAllService _syncAllService;

        private Category? _editingCategory;

        [ObservableProperty]
        private string categoryName = "";

        [ObservableProperty]
        private string note = "";

        [ObservableProperty]
        private decimal budgetedAmount = 0;

        // True when adding a new category
        public bool IsCreating { get; private set; }

        // True when editing an existing category
        public bool IsEditing => !IsCreating;

        public CategoryPopupVM(
            Popup popup,
            SessionUser su,
            IService<Category> categoryDb,
            SyncAllService syncAllService,
            Category? existingCategory = null)
        {
            _popup = popup;
            _su = su;
            _categoryDb = categoryDb;
            _syncAllService = syncAllService;

            SaveImage = "save.jpg";
            Cancel_ = "cancel.jpg";
            Delbtn = "delbtn.png";

            SetEditingCategory(existingCategory);
        }

        // Sets the popup mode: Add or Edit
        private void SetEditingCategory(Category? category)
        {
            _editingCategory = category;

            if (_editingCategory != null)
            {
                IsCreating = false;
                Title = "Edit Category";

                CategoryName = _editingCategory.CategoryName ?? "";
                Note = _editingCategory.Note ?? "";
            }
            else
            {
                IsCreating = true;
                Title = "Add Category";

                CategoryName = "";
                Note = "";
            }

            OnPropertyChanged(nameof(IsCreating));
            OnPropertyChanged(nameof(IsEditing));
        }

        [RelayCommand]
        private void Cancel()
        {
            _popup.Close(null);
        }

        [RelayCommand]
        private async Task Delete()
        {
            if (IsBusy)
                return;

            try
            {
                IsBusy = true;

                if (_editingCategory == null)
                {
                    await Shell.Current.DisplayAlertAsync("Error", "No category was selected.", "Ok");
                    return;
                }

                bool confirmDelete = await Shell.Current.DisplayAlertAsync(
                    "Delete",
                    "Are you sure you want to delete the selected category?",
                    "Ok",
                    "Cancel");

                if (!confirmDelete)
                    return;

                // Prevent deleting a category that already has budgets attached
                var budget = _editingCategory.CategoryBudget;

                if (budget != null && budget.Count > 0)
                {
                    await Shell.Current.DisplayAlertAsync(
                        "Error",
                        "Selected category has budgets attached,\ntherefore it cannot be deleted.",
                        "Ok");

                    return;
                }

                // Soft delete instead of removing the record from SQLite
                _editingCategory.IsDeleted = true;
                _editingCategory.IsDirty = true;
                _editingCategory.UpdatedAtUtc = DateTime.UtcNow;

                int result = await _categoryDb.UpdateItemAsync(_editingCategory);

                if (result > 0)
                {
                    // Push changes only after local delete/update succeeds
                    await new HasInternet().TryPushAsync(_su.firebaseId, _syncAllService);

                    await Shell.Current.DisplayAlertAsync(
                        "Success",
                        "Category deleted successfully.",
                        "Ok");

                    _popup.Close(true);
                }
                else
                {
                    await Shell.Current.DisplayAlertAsync(
                        "Error",
                        "Category could not be deleted.",
                        "Ok");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync(
                    "Error",
                    $"Something went wrong. Category could not be deleted.\n{ex.Message}",
                    "Ok");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task Save()
        {
            if (IsBusy)
                return;

            try
            {
                IsBusy = true;

                if (string.IsNullOrWhiteSpace(CategoryName))
                {
                    await Shell.Current.DisplayAlertAsync(
                        "Invalid",
                        "Category name is required.",
                        "OK");

                    return;
                }

                string trimmedCategoryName = CategoryName.Trim();
                string trimmedNote = Note?.Trim() ?? "";

                var existingCategories = await _categoryDb.GetItemsForUserAsync(_su.Id);

                // Check for duplicate category name for the same user
                if (existingCategories != null)
                {
                    foreach (var category in existingCategories)
                    {
                        bool sameName = category.CategoryName != null &&
                                        category.CategoryName.Equals(
                                            trimmedCategoryName,
                                            StringComparison.OrdinalIgnoreCase);

                        bool differentCategory = _editingCategory == null ||
                                                 !_editingCategory.Id.Equals(category.Id);

                        bool activeCategory = !category.IsDeleted;

                        if (sameName && differentCategory && activeCategory)
                        {
                            await Shell.Current.DisplayAlertAsync(
                                "Duplicate",
                                "A category with this name already exists.",
                                "OK");

                            return;
                        }
                    }
                }

                // UPDATE EXISTING CATEGORY
                if (IsEditing && _editingCategory != null)
                {
                    _editingCategory.UserId = _su.Id;
                    _editingCategory.CategoryName = trimmedCategoryName;
                    _editingCategory.Note = trimmedNote;

                    // Mark record for Firebase sync
                    _editingCategory.IsDirty = true;
                    _editingCategory.UpdatedAtUtc = DateTime.UtcNow;

                    int result = await _categoryDb.UpdateItemAsync(_editingCategory);

                    if (result > 0)
                    {
                        // Push only after local update succeeds
                        await new HasInternet().TryPushAsync(_su.firebaseId, _syncAllService);

                        await Shell.Current.DisplayAlertAsync(
                            "Success",
                            "Category updated successfully.",
                            "OK");

                        _popup.Close(_editingCategory);
                    }
                    else
                    {
                        await Shell.Current.DisplayAlertAsync(
                            "Error",
                            "Category could not be updated.",
                            "OK");
                    }

                    return;
                }

                // CREATE NEW CATEGORY
                var newCategory = new Category
                {
                    UserId = _su.Id,
                    CategoryName = trimmedCategoryName,
                    Note = trimmedNote,

                    // Mark new record for Firebase sync
                    IsDirty = true,
                    IsDeleted = false,
                    UpdatedAtUtc = DateTime.UtcNow
                };

                int addResult = await _categoryDb.AddItemAsync(newCategory);

                if (addResult > 0)
                {
                    // Push only after local insert succeeds
                    await new HasInternet().TryPushAsync(_su.firebaseId, _syncAllService);

                    await Shell.Current.DisplayAlertAsync(
                        "Success",
                        "Category saved successfully.",
                        "OK");

                    _popup.Close(newCategory);
                }
                else
                {
                    await Shell.Current.DisplayAlertAsync(
                        "Error",
                        "Category could not be saved.",
                        "OK");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync(
                    "Error",
                    $"Failed to save category: {ex.Message}",
                    "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}