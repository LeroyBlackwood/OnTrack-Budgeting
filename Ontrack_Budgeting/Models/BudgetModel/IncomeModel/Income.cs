using SQLite;
using System.Collections.ObjectModel;

namespace OnTrack_Budgeting.Models.BudgetModel.IncomeModel
{

    public class Income : BaseEntity
    {
        public string IncomeSourceId { get; set; } = "";
        [Ignore] public IncomeSource_? IncomeSource { get; set; }
        public decimal Amount { get; set; }
        public DateTime IncomeDate { get; set; }

        // Optional: Link to a budget period
        public string BudgetPeriodId { get; set; } = "";
        [Ignore]public BudgetingPeriod? BudgetPeriod { get; set; }
    }
}
