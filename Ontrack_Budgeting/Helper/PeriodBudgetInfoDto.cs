using CommunityToolkit.Mvvm.ComponentModel;

namespace OnTrack_Budgeting.Helper
{
    public partial class PeriodBudgetInfoDto : ObservableObject
    {
        public string PeriodId { get; set; } = string.Empty;

        public string? CategoryId { get; set; } = string.Empty;
        public string? CategoryName { get; set; } = string.Empty;

        public bool IsNotBudgeted { get; set; }
        public bool IsBudgeted { get; set; }

        public string? Note { get; set; }

        public string? BudgetId { get; set; } = string.Empty;
        public decimal CategoryBudgetForPeriod { get; set; } = decimal.Zero;
        public decimal TotalExpenseForBudget { get; set; } = decimal.Zero;

        [ObservableProperty]
        private double amountSpentFromBudget;

        [ObservableProperty]
        private string amountSpentFromBudgetPercentage = "0%";
    }
}