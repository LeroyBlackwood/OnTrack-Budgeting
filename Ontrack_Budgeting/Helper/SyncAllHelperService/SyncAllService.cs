using OnTrack_Budgeting.FirebaseApi.Sync;
using OnTrack_Budgeting.Models;
using OnTrack_Budgeting.Models.AddressModel;
using OnTrack_Budgeting.Models.BudgetModel.ExpensesModel;
using OnTrack_Budgeting.Models.BudgetModel.IncomeModel;
namespace OnTrack_Budgeting.Helper.SyncAllHelperService
{
    public class SyncAllService
    {
        private readonly GenericSyncService<User> _userSync;
        private readonly GenericSyncService<Expense> _expenseSync;
        private readonly GenericSyncService<Income> _incomeSync;
        private readonly GenericSyncService<Category> _categorySync;
        private readonly GenericSyncService<BudgetingPeriod> _budgetSync;

        private readonly GenericSyncService<CategoryBudget> _catBudgetSync;

        private readonly GenericSyncService<IncomeSource_> _incomeSourceSync;
        private readonly GenericSyncService<Address> _addressSync;
        private readonly GenericSyncService<Login> _loginSync;

        private readonly GenericSyncService<State> _stateSync;
        private readonly GenericSyncService<Country> _countrySync;

        public SyncAllService(
            GenericSyncService<User> userSync,
            GenericSyncService<Expense> expenseSync,
            GenericSyncService<Income> incomeSync,
            GenericSyncService<Category> categorySync,
            GenericSyncService<BudgetingPeriod> budgetSync,
            GenericSyncService<CategoryBudget> catBudgetSync,

        GenericSyncService<IncomeSource_> incomeSourceSync,
        GenericSyncService<Address> addressSync,
        GenericSyncService<Login> loginSync,

        GenericSyncService<State> stateSync,
        GenericSyncService<Country> countrySync


            )
        {
            _userSync = userSync;
            _expenseSync = expenseSync;
            _incomeSync = incomeSync;
            _categorySync = categorySync;
            _budgetSync = budgetSync;
            _addressSync = addressSync;
            _loginSync = loginSync;
            _stateSync = stateSync;
            _countrySync = countrySync;
            _incomeSourceSync = incomeSourceSync;
            _catBudgetSync = catBudgetSync;
        }

        // Pulls all entities for the specified Firebase user ID from
        // the remote Firebase Firestore database
        public async Task PullAllAsync(string firebaseUid)
        {
            await _userSync.PullAsync(firebaseUid);
            await _expenseSync.PullAsync(firebaseUid);
            await _incomeSync.PullAsync(firebaseUid);
            await _categorySync.PullAsync(firebaseUid);
            await _budgetSync.PullAsync(firebaseUid);
            await _catBudgetSync.PullAsync(firebaseUid);
            await _incomeSourceSync.PullAsync(firebaseUid);
            await _addressSync.PullAsync(firebaseUid);
            await _loginSync.PullAsync(firebaseUid);
            await _stateSync.PullAsync(firebaseUid);
            await _countrySync.PullAsync(firebaseUid);
        }

        // Pushes all dirty (modified) entities for the specified
        // Firebase user ID to the remote Firebase Firestore database.
        // It calls the PushDirtyAsync method for each entity type to ensure that
        // all changes are synchronized with the remote database.
        public async Task PushAllAsync(string firebaseUid)
        {
            await _userSync.PushDirtyAsync(firebaseUid);
            await _expenseSync.PushDirtyAsync(firebaseUid);
            await _incomeSync.PushDirtyAsync(firebaseUid);
            await _categorySync.PushDirtyAsync(firebaseUid);
            await _budgetSync.PushDirtyAsync(firebaseUid);
            await _catBudgetSync.PushDirtyAsync(firebaseUid);
            await _incomeSourceSync.PushDirtyAsync(firebaseUid);
            await _addressSync.PushDirtyAsync(firebaseUid);
            await _loginSync.PushDirtyAsync(firebaseUid);
            await _stateSync.PushDirtyAsync(firebaseUid);
            await _countrySync.PushDirtyAsync(firebaseUid);
        }
    }
}