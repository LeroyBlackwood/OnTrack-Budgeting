namespace OnTrack_Budgeting.Helper
{
    public partial class Loader
    {
        public class IncomeList
        {
            public List<IncomeDto> Incomes { get; set; } = [];
            public decimal Total { get; set; }
        }

    }
}