namespace OnTrack_Budgeting.Helper
{

    public class PeriodDto
    {
        public string PeriodId { get; set; } = string.Empty;
        public string BudgetPeriod { get; set; } = string.Empty;

        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
    }

}