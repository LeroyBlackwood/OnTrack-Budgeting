using OnTrack_Budgeting.Models;
using OnTrack_Budgeting.Models.AddressModel;
using OnTrack_Budgeting.Models.BudgetModel.ExpensesModel;
using OnTrack_Budgeting.Models.BudgetModel.IncomeModel;

namespace OnTrack_Budgeting.FirebaseApi.Sync
{
    public sealed class SyncService
    {
        private readonly GenericSyncService<User> _users;
        private readonly GenericSyncService<Address> _addresses;
        private readonly GenericSyncService<BudgetingPeriod> _budgetingPeriods;
        private readonly GenericSyncService<IncomeSource_> _incomeSources;
        private readonly GenericSyncService<Category> _categories;
        private readonly GenericSyncService<Income> _incomes;
        private readonly GenericSyncService<CategoryBudget> _categoryBudgets;
        private readonly GenericSyncService<Expense> _expenses;

        // The constructor of the SyncService class initializes the service with instances of GenericSyncService for each entity type (User, Address, BudgetingPeriod, IncomeSource_, Category, Income, CategoryBudget, Expense).
        // These instances are typically injected via dependency injection and are responsible for handling the synchronization logic for their respective entity types.
        public SyncService(
            GenericSyncService<User> users,
            GenericSyncService<Address> addresses,
            GenericSyncService<BudgetingPeriod> budgetingPeriods,
            GenericSyncService<IncomeSource_> incomeSources,
            GenericSyncService<Category> categories,
            GenericSyncService<Income> incomes,
            GenericSyncService<CategoryBudget> categoryBudgets,
            GenericSyncService<Expense> expenses)
        {
            _users = users;
            _addresses = addresses;
            _budgetingPeriods = budgetingPeriods;
            _incomeSources = incomeSources;
            _categories = categories;
            _incomes = incomes;
            _categoryBudgets = categoryBudgets;
            _expenses = expenses;
        }

        // This method orchestrates the push synchronization process for all entities.
        // It sequentially calls the PushDirtyAsync method for each entity type, ensuring that all dirty records are pushed to Firebase Firestore.
        // The method accepts a firebaseUID to identify the user and an optional CancellationToken to allow for cancellation of the synchronization process if needed.
        public async Task RunPushSyncAsync(string firebaseUID, CancellationToken cancellationToken = default)
        {
            await _users.PushDirtyAsync(firebaseUID, cancellationToken);
            await _addresses.PushDirtyAsync(firebaseUID, cancellationToken);
            await _budgetingPeriods.PushDirtyAsync(firebaseUID, cancellationToken);
            await _incomeSources.PushDirtyAsync(firebaseUID, cancellationToken);
            await _categories.PushDirtyAsync(firebaseUID, cancellationToken);
            await _incomes.PushDirtyAsync(firebaseUID, cancellationToken);
            await _categoryBudgets.PushDirtyAsync(firebaseUID, cancellationToken);
            await _expenses.PushDirtyAsync(firebaseUID, cancellationToken);
        }
    }
}
    