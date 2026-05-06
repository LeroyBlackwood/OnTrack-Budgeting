using SQLite;

namespace OnTrack_Budgeting.Models.BudgetModel.ExpensesModel
{
    public class Category : BaseEntity
    {
        public string? UserId { get; set; }
        public string CategoryName { get; set; } = "";
        public string Note { get; set; } = "";

        [Ignore] public ICollection<CategoryBudget>? CategoryBudget { get; set; } = [];



    }


}
