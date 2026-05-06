using SQLite;

namespace OnTrack_Budgeting.Models.BudgetModel.IncomeModel
{
    public class  BudgetingPeriod : BaseEntity
    {
        public string UserId { get; set; } = "";
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }

    }
    
}
