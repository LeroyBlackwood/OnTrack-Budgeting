using SQLite;
using System.Collections.ObjectModel;

namespace OnTrack_Budgeting.Models.BudgetModel.IncomeModel
{
    public class IncomeSource_ : BaseEntity
    {
        public string? UserId { get; set; }

        public string SourceName { get; set; } = "";
    }
}
