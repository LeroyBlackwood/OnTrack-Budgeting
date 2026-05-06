namespace OnTrack_Budgeting.Helper
{

    public class IncomeDto
    {
        public string IncomeSourceId { get; set; } = string.Empty;
        public string IncomeSourceName { get; set; } = string.Empty;
        
        public string IncomePeriodId { get; set; } = string.Empty;
        public string IncomePeriod { get; set; } = string.Empty;

        public string IncomeId { get; set; } = string.Empty;
        public decimal IncomeAmount { get; set; } = decimal.Zero;

        public DateTime IncomeDate {  get; set; }
    }

}