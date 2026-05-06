using CommunityToolkit.Mvvm.ComponentModel;
using OnTrack_Budgeting.FirebaseApi.Sync;
using OnTrack_Budgeting.IServices;
using OnTrack_Budgeting.Models.BudgetModel.ExpensesModel;
using OnTrack_Budgeting.Models.BudgetModel.IncomeModel;
using OnTrack_Budgeting.Services;
using OnTrack_Budgeting.SessionHandler;

namespace OnTrack_Budgeting.Helper
{
    public partial class Loader
    {

        private readonly IService<IncomeSource_> _incomeSourceDb;
        private readonly IIncomeService _incomeWithSource;
        private readonly IExpenseService _expenseService;
        private readonly IService<Category> _categoryDb;
        private readonly SessionUser _su;
        private readonly SyncService _syncService;

        private readonly IService<BudgetingPeriod> _budgetingPeriodDb;
        private readonly IService<CategoryBudget> _budgetedAmtDb;
        private readonly IBudgetedAmtService _budgetedAmtService;
        public Loader(IService<IncomeSource_> incomeSourceDb,
            IIncomeService incomeWithSource,
            IExpenseService expenseService,
            IService<Category> categoryDb,
            SessionUser su,
            IService<BudgetingPeriod> budgetingPeriodDb,
            IService<CategoryBudget> budgetedAmtDb,
            IBudgetedAmtService budgetedAmtService,
            SyncService syncService
            )
        {
            _expenseService = expenseService;
            _su = su;
            _categoryDb = categoryDb;
            _incomeSourceDb = incomeSourceDb;
            _budgetingPeriodDb = budgetingPeriodDb;
            _incomeWithSource = incomeWithSource;
            _budgetedAmtDb = budgetedAmtDb;
            _budgetedAmtService = budgetedAmtService;
            _syncService = syncService;
        }

        // Main Page loader+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
        public async Task<List<PeriodBudgetInfoDto>> LoadBudgetsByCategories(PeriodDto selectedBudgetingPeriod)
        {
            var results = new List<PeriodBudgetInfoDto>();

            if (selectedBudgetingPeriod == null || string.IsNullOrWhiteSpace(selectedBudgetingPeriod.PeriodId))
                return results;

            var categories = await _categoryDb.GetItemsForUserAsync(_su.Id) ?? new List<Category>();

            var activeCategories = categories
                .Where(c => !c.IsDeleted)
                .OrderBy(c => c.CategoryName)
                .ToList();

            if (!activeCategories.Any())
                return results;

            foreach (var category in activeCategories)
            {
                var periodBudget = new PeriodBudgetInfoDto
                {
                    PeriodId = selectedBudgetingPeriod.PeriodId,
                    CategoryId = category.Id,
                    CategoryName = category.CategoryName,
                    Note = category.Note,
                    IsNotBudgeted = true,
                    IsBudgeted = false,
                    BudgetId = string.Empty,
                    CategoryBudgetForPeriod = 0,
                    TotalExpenseForBudget = 0
                };

                var budgetsForCategory = await _budgetedAmtService.GetBudgetedAmtByCategoryId(category.Id)
                                         ?? new List<CategoryBudget>();

                var selectedBudget = budgetsForCategory.FirstOrDefault(x =>
                    !x.IsDeleted &&
                    x.BudgetPeriodId == selectedBudgetingPeriod.PeriodId);

                if (selectedBudget != null)
                {
                    periodBudget.IsNotBudgeted = false;
                    periodBudget.IsBudgeted = true;
                    periodBudget.BudgetId = selectedBudget.Id;
                    periodBudget.CategoryBudgetForPeriod = selectedBudget.BudgetAmount;

                    var expenses = await _expenseService.GetExpenseByBudgetedAmtId(selectedBudget.Id)
                                  ?? new List<Expense>();

                    periodBudget.TotalExpenseForBudget = expenses
                        .Where(x => !x.IsDeleted)
                        .Sum(x => x.Amount);
                }

                var exp = periodBudget.TotalExpenseForBudget;
                var bud = periodBudget.CategoryBudgetForPeriod;

                double progress = 0;

                if (bud > 0)
                {
                    progress = (double)(exp / bud);
                }

                // clamp between 0 and 1 for ProgressBar
                progress = Math.Min(Math.Max(progress, 0), 1);

                periodBudget.AmountSpentFromBudget = progress;

                // percentage (can go above 100 if overspending)
                var percentage = bud > 0 ? (exp / bud) * 100 : 0;

                periodBudget.AmountSpentFromBudgetPercentage = $"{percentage:0.##}%";
                results.Add(periodBudget);
            }

            return results;
        }
        //Loading Incomes
        public async Task<(List<IncomeDto>, IncomeList)> LoadPeriodIncomes(PeriodDto selectedBudgetingPeriod)
        {
            var results = new List<IncomeDto>();
            var results2 = new IncomeList();

            var loadedIncomeSource = await _incomeSourceDb.GetItemsForUserAsync(_su.Id) ?? new List<IncomeSource_>();

            loadedIncomeSource = loadedIncomeSource
                .Where(x => !x.IsDeleted)
                .OrderBy(x => x.SourceName)
                .ToList();

            if (!loadedIncomeSource.Any())
                return (results, results2);

            foreach (var incomeSource in loadedIncomeSource)
            {
                var incomeForSource = await _incomeWithSource.GetIncomeByIncomeSourceId(incomeSource.Id)
                                     ?? new List<Income>();

                var filteredIncomes = incomeForSource
                    .Where(x => !x.IsDeleted && x.BudgetPeriodId == selectedBudgetingPeriod.PeriodId)
                    .ToList();

                if (!filteredIncomes.Any())
                    continue;

                foreach (var income in filteredIncomes)
                {
                    var period = await _budgetingPeriodDb.GetItemByIdAsync(selectedBudgetingPeriod.PeriodId);
                    var incomeDto = new IncomeDto
                    {
                        IncomeSourceId = incomeSource.Id,
                        IncomeSourceName = incomeSource.SourceName,
                        IncomeId = income.Id,
                        IncomeAmount = income.Amount,
                        IncomeDate = income.IncomeDate.Date,
                        IncomePeriodId = selectedBudgetingPeriod.PeriodId,
                        IncomePeriod = selectedBudgetingPeriod.BudgetPeriod
                    };

                    results.Add(incomeDto);
                    results2.Incomes.Add(incomeDto);
                }
            }

            results2.Total = results2.Incomes.Sum(x => x.IncomeAmount);
            return (results, results2);
        }

        // Load Categories
        public async Task<List<CategoryDto>> LoadCategories()
        {
            var results = new List<CategoryDto>();

            var categories = await _categoryDb.GetItemsForUserAsync(_su.Id) ?? new List<Category>();

            categories = categories
                .Where(x => !x.IsDeleted)
                .OrderBy(x => x.CategoryName)
                .ToList();

            if (!categories.Any())
                return results;

            foreach (var category in categories)
            {
                var dto = new CategoryDto
                {
                    CategoryId = category.Id,
                    CategoryName = category.CategoryName
                };

                results.Add(dto);
            }

            return results;
        }

        //Load Budget Periods
        public async Task<List<PeriodDto>> LoadBudgetPeriods()
        {
            var result = new List<PeriodDto>();

            var today = DateTime.UtcNow.Date;

            var loadedPeriod = await _budgetingPeriodDb.GetItemsForUserAsync(_su.Id)
                ?? new List<BudgetingPeriod>();

            loadedPeriod = [.. loadedPeriod.Where(x => !x.IsDeleted)];

            if (!loadedPeriod.Any()) return result;

            foreach (var item in loadedPeriod)
            {
                var period = new PeriodDto
                {
                    PeriodId = item.Id,
                    PeriodStart = item.PeriodStart,
                    PeriodEnd = item.PeriodEnd,
                    BudgetPeriod = $"{item.PeriodStart:yyyy-MMM-dd} - {item.PeriodEnd:yyyy-MMM-dd}"
                };
                result.Add(period);

            }
            return result;

        }

        // Just income Source
        public async Task<List<IncomeSourceDto>> LoadIncomeSources()
        {
            var results = new List<IncomeSourceDto>();

            var incomeSources = await _incomeSourceDb.GetItemsForUserAsync(_su.Id)
                                ?? new List<IncomeSource_>();

            incomeSources = incomeSources
                .Where(x => !x.IsDeleted)
                .OrderBy(x => x.SourceName)
                .ToList();

            if (!incomeSources.Any())
                return results;

            foreach (var source in incomeSources)
            {
                var dto = new IncomeSourceDto
                {
                    IncomeSourceId = source.Id,
                    IncomeSourceName = source.SourceName
                };

                results.Add(dto);
            }

            return results;
        }

    }
}